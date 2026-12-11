using HarmonyLib;
using Il2CppAC;
using UnityEngine;
using UnityEngine.SceneManagement;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

namespace SallyFaceAccess;

/// <summary>
/// The tester's toolbox (development tool, setting TesterToolbox, off by default): an entry on
/// the title screen that loads any scene, or a ready-made test spot whose story variables and
/// items are set first so its feature works straight from the title screen.
///
/// The entry reuses the title menu's hidden "Change User" button (Xbox only), so it sits in the
/// game's own layout. The toolbox itself is a list the mod speaks: up and down to move, Page
/// Up and Page Down by ten, Enter to choose, Backspace to go back or close. F2 on the title
/// screen opens it too.
///
/// Once anything is loaded from it, the session is a test session: nothing is saved (slot 0 is
/// also the autosave) and no achievement is unlocked, until the game is restarted. The saves
/// are backed up before the first load.
/// </summary>
internal static class Toolbox
{
    private const string TitleMenu = "Start Screen 2", EntryButton = "ChangeUser";

    /// <summary>Something was loaded from the toolbox this session: saves and achievements are off.</summary>
    public static bool TestSession { get; private set; }

    public static bool IsOpen => _open;

    private sealed record Entry(string Name, System.Action Choose);

    private static bool _open;
    private static readonly Stack<(List<Entry> Items, int Index)> _levels = new();
    private static List<Entry> _items = new();
    private static int _index;
    private static bool _shownEntry;

    public static bool Enabled => Settings.TesterToolbox;

    /// <summary>The spoken name of the borrowed title-menu button.</summary>
    public static string LabelFor(string menu, string element) =>
        Enabled && menu == TitleMenu && element == EntryButton ? "Tester's toolbox" : null;

    public static void Tick()
    {
        if (!Enabled) return;
        After();
        ShowEntry();
        // F2 on the title screen as well, in case keyboard navigation does not reach the button.
        if (!_open && Input.GetKeyDown(KeyCode.F2) && PlayerMenus.GetMenuWithName(TitleMenu)?.IsOn() == true) { Open(); return; }
        if (!_open) return;
        if (Input.GetKeyDown(KeyCode.DownArrow)) Move(1);
        else if (Input.GetKeyDown(KeyCode.UpArrow)) Move(-1);
        else if (Input.GetKeyDown(KeyCode.PageDown)) Move(10);
        else if (Input.GetKeyDown(KeyCode.PageUp)) Move(-10);
        else if (Input.GetKeyDown(KeyCode.Home)) { _index = 0; Speak(); }
        else if (Input.GetKeyDown(KeyCode.End)) { _index = _items.Count - 1; Speak(); }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) _items[_index].Choose();
        else if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Escape)) Back();
    }

    /// <summary>
    /// Keeps the "Change User" button visible on the title menu: the menu's turn-on script hides
    /// it again on PC, so it is checked every frame the menu is on.
    /// </summary>
    private static void ShowEntry()
    {
        var m = PlayerMenus.GetMenuWithName(TitleMenu);
        if (m == null || !m.IsOn()) { _shownEntry = false; return; }
        var el = m.GetElementWithName(EntryButton);
        if (el == null || el.IsVisible) return;
        el.IsVisible = true;
        m.ResetVisibleElements();
        m.Recalculate();
        if (!_shownEntry) Log.Info("Toolbox", "entry shown on the title menu");
        _shownEntry = true;
    }

    // ---- the list ---------------------------------------------------------------------------

    private static void Open()
    {
        _open = true;
        _levels.Clear();
        PlayerMenus.GetMenuWithName(TitleMenu)?.TurnOff(false);
        _items = Root();
        _index = 0;
        Speech.Say("Tester's toolbox. Up and down to move, Enter to choose, Backspace to go back. " +
                   (TestSession ? "" : "Loading anything starts a test session: no saving and no achievements until you restart the game. ") +
                   Describe(), interrupt: true);
    }

    private static void Close()
    {
        _open = false;
        _levels.Clear();
        var m = PlayerMenus.GetMenuWithName(TitleMenu);
        if (m != null && SceneManager.GetActiveScene().buildIndex == 0) m.TurnOn(false);
        Speech.Say("Toolbox closed", interrupt: true);
    }

    private static void Push(List<Entry> items)
    {
        _levels.Push((_items, _index));
        _items = items;
        _index = 0;
        Speak();
    }

    private static void Back()
    {
        if (_levels.Count == 0) { Close(); return; }
        (_items, _index) = _levels.Pop();
        Speak();
    }

    private static void Move(int by)
    {
        _index = Math.Clamp(_index + by, 0, _items.Count - 1);
        Speak();
    }

    private static string Describe() => $"{_items[_index].Name}, {_index + 1} of {_items.Count}";

    private static void Speak() => Speech.Say(Describe(), interrupt: true);

    private static List<Entry> Root()
    {
        var root = new List<Entry> { new("Test spots", () => Push(SpotEntries())) };
        foreach (var (title, scenes) in Episodes())
            root.Add(new($"{title} scenes, {scenes.Count}", () => Push(scenes.Select(s => new Entry(s.Label, () => Load(s.Index, null))).ToList())));
        root.Add(new("Close", Close));
        return root;
    }

    private static List<Entry> SpotEntries() =>
        TestSpots.All.Select(s => new Entry($"{s.Name}: {s.Note}", () => Load(-1, s))).ToList();

    /// <summary>Every build scene but the title, grouped by episode ("03_x" is Episode 3; no prefix, Episode 1).</summary>
    private static List<(string Title, List<(int Index, string Label)> Scenes)> Episodes()
    {
        var groups = new SortedDictionary<int, List<(int, string)>>();
        for (var i = 1; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            var name = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            var ep = name.Length > 3 && name[0] == '0' && char.IsDigit(name[1]) && name[2] == '_' ? name[1] - '0' : 1;
            if (!groups.TryGetValue(ep, out var list)) groups[ep] = list = new();
            string area = null;
            try { area = WorldTables.Area(name); } catch { }
            list.Add((i, area != null && !area.Equals(name, StringComparison.OrdinalIgnoreCase) ? $"{name}, {area}" : name));
        }
        return groups.Select(g => ($"Episode {g.Key}", g.Value)).ToList();
    }

    // ---- loading ----------------------------------------------------------------------------

    private static void Load(int index, TestSpots.Spot spot)
    {
        if (spot != null)
        {
            index = SceneIndex(spot.Scene);
            if (index < 0) { Speech.Say($"No scene called {spot.Scene}", interrupt: true); return; }
        }
        if (!TestSession)
        {
            try { TourMode.BackUpSaves(); } catch (Exception ex) { Log.Warn("Toolbox", "save backup failed: " + ex.Message); }
            TestSession = true;
        }
        if (spot != null) Prepare(spot);
        _pending = spot;
        _open = false;
        _levels.Clear();
        Log.Info("Toolbox", $"loading {index} {(spot != null ? spot.Name : "")}");
        Speech.Say("Loading", interrupt: true);
        KickStarter.sceneChanger.ChangeScene(new SceneInfo(index), false, true);
    }

    private static void Prepare(TestSpots.Spot spot)
    {
        // The puzzles share scratch variables; a spot starts from cleared ones.
        SetVar(17, 0);
        for (var id = 33; id <= 43; id++) SetVar(id, 0);
        foreach (var (id, value) in spot.Vars) SetVar(id, value);
        if (spot.Player >= 0) SwitchPlayer(spot.Player);
        Give(spot.Items);
    }

    private static void SetVar(int id, int value)
    {
        var v = GlobalVariables.GetVariable(id);
        if (v == null) { Log.Warn("Toolbox", $"no variable {id}"); return; }
        v.SetValue(value);
    }

    private static void Give(int[] items)
    {
        if (KickStarter.runtimeInventory == null) return;
        foreach (var item in items) KickStarter.runtimeInventory.Add(item, 1, false, -1, false);
    }

    /// <summary>Makes another of the game's player characters the player, as the game's own switches do.</summary>
    private static void SwitchPlayer(int id)
    {
        if (KickStarter.player != null && KickStarter.player.ID == id) return;
        var prefab = KickStarter.settingsManager?.GetPlayerPrefab(id);
        if (prefab?.playerOb == null) { Log.Warn("Toolbox", $"no player {id}"); return; }
        KickStarter.ResetPlayer(prefab.playerOb, id, true, Quaternion.identity, false, true, false, true);
        Log.Info("Toolbox", $"player is now {id}");
    }

    // A spot's settings that must wait until the scene's own start scripts have run.
    private static TestSpots.Spot _after;
    private static float _afterAt;

    public static void OnSceneLoaded()
    {
        if (_pending == null) return;
        _after = _pending;
        _pending = null;
        _afterAt = Time.unscaledTime + 2.5f;
    }

    private static TestSpots.Spot _pending;

    private static void After()
    {
        if (_after == null || Time.unscaledTime < _afterAt) return;
        var spot = _after;
        _after = null;
        foreach (var (id, value) in spot.AfterVars) SetVar(id, value);
        Give(spot.AfterItems);
        if (spot.UnlockR)
        {
            var r = PlayerMenus.GetMenuWithName("R");
            if (r != null) r.isLocked = false;
        }
        Log.Info("Toolbox", $"{spot.Name} ready");
        Speech.Say($"{spot.Name} ready", interrupt: false);
    }

    private static int SceneIndex(string scene)
    {
        for (var i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            if (Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i)) == scene) return i;
        return -1;
    }

    // ---- hooks ------------------------------------------------------------------------------

    // The borrowed button opens the toolbox instead of the Xbox user switch.
    [HarmonyPatch(typeof(MenuButton), nameof(MenuButton.ProcessClick))]
    private static class Click
    {
        private static bool Prefix(MenuButton __instance, Menu _menu)
        {
            try
            {
                if (!Enabled || _menu == null || _menu.title != TitleMenu || __instance.title != EntryButton) return true;
                Open();
                return false;
            }
            catch (Exception ex) { Log.Once("Toolbox.Click", ex); return true; }
        }
    }

    // No achievement is unlocked in a test session, on any platform.
    private static bool NoUnlock(ref float __result)
    {
        if (!TestSession) return true;
        Log.Info("Toolbox", "achievement unlock skipped (test session)");
        __result = 0f;
        return false;
    }

    [HarmonyPatch(typeof(ActionUnlockAchievementSteam), nameof(ActionUnlockAchievementSteam.Run))]
    private static class NoSteam { private static bool Prefix(ref float __result) => NoUnlock(ref __result); }

    [HarmonyPatch(typeof(ActionUnlockAchievementGOG), nameof(ActionUnlockAchievementGOG.Run))]
    private static class NoGog { private static bool Prefix(ref float __result) => NoUnlock(ref __result); }

    [HarmonyPatch(typeof(ActionUnlockAchievementEOS), nameof(ActionUnlockAchievementEOS.Run))]
    private static class NoEos { private static bool Prefix(ref float __result) => NoUnlock(ref __result); }
}
