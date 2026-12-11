using MelonLoader;
using MelonLoader.Utils;

[assembly: MelonInfo(typeof(SallyFaceAccess.Mod), "Sally Face Access", "1.2.0", "president-lion")]
[assembly: MelonGame("Steve Gabry", "Sally Face")]

namespace SallyFaceAccess;

/// <summary>Entry point: starts speech, applies the hooks, and runs the per-frame tick.</summary>
public sealed class Mod : MelonMod
{
    private bool _dumpedThisSession;
    private bool _announced;
    private float _nextHeartbeat;

    public override void OnInitializeMelon()
    {
        Log.Init(LoggerInstance);
        Settings.Init();
        Speech.Preload(MelonEnvironment.UserLibsDirectory);
        Speech.Init(Settings.Backend);
        // "Loaded" waits for the game's language (see OnUpdate), at most a few seconds.
    }

    public override void OnLateInitializeMelon()
    {
        if (Settings.RunInBackground) UnityEngine.Application.runInBackground = true;
    }

    public override void OnUpdate()
    {
        if (Settings.DebugLog && UnityEngine.Time.unscaledTime >= _nextHeartbeat)
        {
            _nextHeartbeat = UnityEngine.Time.unscaledTime + 3f;
            try { Heartbeat(); } catch (Exception ex) { Log.Once("Heartbeat", ex); }
        }

        try { LocSync.Tick(); }
        catch (Exception ex) { Log.Once("LocSync", ex); }
        if (!_announced && (LocSync.Ready || UnityEngine.Time.realtimeSinceStartup > 15f))
        {
            _announced = true;
            Speech.Say(Strings.Loaded);
        }

        try { Toolbox.Tick(); }
        catch (Exception ex) { Log.Once("Toolbox", ex); }

        try { Hotkeys.Tick(); }
        catch (Exception ex) { Log.Once("Hotkeys", ex); }

        try { MenuHandler.Tick(); }
        catch (Exception ex) { Log.Once("MenuHandler", ex); }

        try { DialogueHandler.Tick(); }
        catch (Exception ex) { Log.Once("DialogueHandler", ex); }

        try { InventoryHandler.Tick(); }
        catch (Exception ex) { Log.Once("InventoryHandler", ex); }

        try { WorldHandler.Tick(); }
        catch (Exception ex) { Log.Once("WorldHandler", ex); }

        try { ItemHints.Tick(); }
        catch (Exception ex) { Log.Once("ItemHints", ex); }

        try { GoalHandler.Tick(); }
        catch (Exception ex) { Log.Once("GoalHandler", ex); }
        try { Detector.Tick(); }
        catch (Exception ex) { Log.Once("Detector", ex); }
        try { SelfTest.Tick(); }
        catch (Exception ex) { Log.Once("SelfTest", ex); }
        try { Arena.Tick(); }
        catch (Exception ex) { Log.Once("Arena", ex); }
        try { Endless.Tick(); }
        catch (Exception ex) { Log.Once("Endless", ex); }
        try { StoryPuzzles.Tick(); }
        catch (Exception ex) { Log.Once("StoryPuzzles", ex); }
        try { Clumpy.Tick(); }
        catch (Exception ex) { Log.Once("Clumpy", ex); }
        try { FinalFights.Tick(); }
        catch (Exception ex) { Log.Once("FinalFights", ex); }
        try { TempleStealth.Tick(); }
        catch (Exception ex) { Log.Once("TempleStealth", ex); }
        try { Puzzles.Tick(); }
        catch (Exception ex) { Log.Once("Puzzles", ex); }
        try { Footsteps.Tick(); }
        catch (Exception ex) { Log.Once("Footsteps", ex); }
        try { TopDownAudio.Tick(); }
        catch (Exception ex) { Log.Once("TopDownAudio", ex); }

        try { CutsceneHandler.Tick(); }
        catch (Exception ex) { Log.Once("CutsceneHandler", ex); }

        try { TourMode.Tick(); }
        catch (Exception ex) { Log.Once("TourMode", ex); }

        // Write the text dump once per session as soon as AC's managers exist, if there
        // is not one already. F11 rewrites it on demand.
        if (!_dumpedThisSession && Settings.DebugLog && TextDump.Ready)
        {
            _dumpedThisSession = true;
            try { if (!File.Exists(Path.Combine(TextDump.DumpDir, "lines.json"))) TextDump.WriteAll(); }
            catch (Exception ex) { Log.Once("Dump.auto", ex); }
            try { if (!File.Exists(AssetDump.File)) AssetDump.Write(); }
            catch (Exception ex) { Log.Once("AssetDump.auto", ex); }
        }
    }

    /// <summary>Diagnostic: proves the tick runs and shows what AC thinks is on screen.</summary>
    private static void Heartbeat()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        var menus = Il2CppAC.KickStarter.playerMenus != null ? Il2CppAC.PlayerMenus.GetMenus(true) : null;
        var on = new List<string>();
        for (var i = 0; menus != null && i < menus.Count; i++)
            if (menus[i] != null && menus[i].IsOn()) on.Add(menus[i].title);
        Log.Info("Beat", $"t={UnityEngine.Time.unscaledTime:0} scene={scene} state={Il2CppAC.KickStarter.stateHandler?.gameState} " +
                         $"menus={(menus == null ? "null" : menus.Count.ToString())} on=[{string.Join(", ", on)}]");
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Log.Debug("Scene", $"loaded {buildIndex} {sceneName}");
        // Each reset on its own, so one failing does not skip the rest.
        void Run(string name, System.Action reset)
        {
            try { reset(); }
            catch (Exception ex) { Log.Once("SceneLoaded." + name, ex); }
        }
        Run("Inventory", InventoryHandler.OnSceneLoaded);
        Run("Goal", GoalHandler.OnSceneLoaded);
        Run("Detector", Detector.OnSceneLoaded);
        Run("Cutscene", () => CutsceneHandler.OnSceneLoaded(sceneName));
        Run("Tour", () => TourMode.OnSceneLoaded(sceneName));
        Run("ItemHints", () => ItemHints.OnSceneLoaded(sceneName));
        Run("World", () => WorldHandler.OnSceneLoaded(sceneName));
        Run("TopDown", () => TopDownAudio.OnSceneLoaded(sceneName));
        Run("Footsteps", Footsteps.OnSceneLoaded);
        Run("Puzzles", () => Puzzles.OnSceneLoaded(sceneName));
        Run("Temple", () => TempleStealth.OnSceneLoaded(sceneName));
        Run("Arena", () => Arena.OnSceneLoaded(sceneName));
        Run("Endless", () => Endless.OnSceneLoaded(sceneName));
        Run("FinalFights", () => FinalFights.OnSceneLoaded(sceneName));
        Run("Clumpy", () => Clumpy.OnSceneLoaded(sceneName));
        Run("StoryPuzzles", () => StoryPuzzles.OnSceneLoaded(sceneName));
        Run("Toolbox", Toolbox.OnSceneLoaded);
        Run("SelfTest", () => SelfTest.OnSceneLoaded(sceneName));
    }

    // After the game's own Update, so volume changes made there are scaled the same frame.
    public override void OnLateUpdate()
    {
        try { RainVolume.LateTick(); }
        catch (Exception ex) { Log.Once("RainVolume", ex); }
    }

    public override void OnDeinitializeMelon() => Speech.Shutdown();
}
