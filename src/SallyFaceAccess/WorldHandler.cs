using Il2CppAC;
using UnityEngine;

namespace SallyFaceAccess;

/// <summary>
/// The room: announces the area on entry, the room within it as the gameplay camera
/// changes, the object the player is in range of (AC's active hotspot - what puts the prompt
/// on screen), and a room scan limited to the player's level and the camera's room.
///   Page Up / Page Down  previous / next object, left to right, with direction and distance
///   Home                 the current scan object again, with its updated distance
///   F4                   where am I: room and how many objects it has
///   F6                   describe the room
/// </summary>
internal static class WorldHandler
{
    // Scenes that are not places.
    private static readonly HashSet<string> NonPlaces = new() { "portableMooseSplash", "loadingScreen", "mainMenu" };

    // Rooms of one scene are stacked in levels about 11 units apart; things within half of
    // that of the player's height are on the player's level.
    private const float LevelHeight = 5.5f;
    // Half a screen's width, for cameras whose projection cannot be read.
    private const float FallbackHalfWidth = 9.6f;

    private static readonly List<Hotspot> _hotspots = new();

    // The room scan: objects and meaningful triggers, left to right.
    private sealed class ScanItem
    {
        public IntPtr Ptr;
        public float X, Y, Z;     // Z is depth, used in the few 3D areas
        public Hotspot Hotspot;   // null for a trigger
        public string Label;      // the trigger's name
    }
    private static readonly List<ScanItem> _scan = new();
    private static readonly Dictionary<IntPtr, string> _names = new();
    private static readonly HashSet<string> _described = new();
    private static float _nextRefresh;
    private static IntPtr _active;
    private static int _scanIndex = -1;
    private static string _scene = "";
    private static string _camera;
    private static float _autoDumpAt;
    private static string _lastView = "";

    public static void OnSceneLoaded(string scene)
    {
        _scene = scene;
        _opensMenu.Clear();
        _hotspots.Clear();
        _scan.Clear();
        _names.Clear();
        Triggers.OnSceneLoaded();
        _active = IntPtr.Zero;
        _scanIndex = -1;
        _nextRefresh = 0;
        _camera = null;
        _lastView = ""; // forces a fresh debug snapshot once the scene's camera is set
        if (!NonPlaces.Contains(scene)) Speech.Say(WorldTables.Area(scene), interrupt: false);
        if (Is3D) Speech.Say(Strings.ThreeDArea, interrupt: false);
    }

    public static void Tick()
    {
        if (KickStarter.player == null || NonPlaces.Contains(_scene)) return;

        // Rooms are told apart by gameplay camera; cutscene cameras are not rooms.
        if (KickStarter.stateHandler?.gameState == GameState.Normal) CheckRoom();

        // Objects appear and disappear as the story moves; re-collect about once a second.
        if (Time.unscaledTime >= _nextRefresh)
        {
            _nextRefresh = Time.unscaledTime + 1f;
            Refresh();
        }

        CheckActive();
        if (!TopDownAudio.IsScene(_scene)) CheckEdge(); // top-down games thud instead
        DebugSnapshots();

        if (Input.GetKeyDown(KeyCode.PageDown)) Scan(+1);
        if (Input.GetKeyDown(KeyCode.PageUp)) Scan(-1);
        if (Input.GetKeyDown(KeyCode.Home)) Scan(0);
        if (Input.GetKeyDown(KeyCode.End) && Is3D) UseScanned();
        if (Input.GetKeyDown(KeyCode.F4)) Speech.Say(_scan.Count == 1 ? string.Format(Strings.RoomSummaryOne, RoomName()) : string.Format(Strings.RoomSummary, RoomName(), _scan.Count));
        if (Input.GetKeyDown(KeyCode.F6))
            Speech.Say(Descriptions.Area(_scene, CameraName()) ?? Strings.NoDescription);
    }

    private static void CheckRoom()
    {
        var cam = CameraName();
        if (cam == _camera) return;
        var first = _camera == null;
        _camera = cam;
        _scanIndex = -1;
        _nextRefresh = 0;
        // The area itself was announced on scene load; later camera changes are rooms.
        if (!first) Speech.Say(RoomName(), interrupt: false);

        // Each description is spoken once per session on arrival; F6 repeats it.
        var description = Descriptions.Area(_scene, cam);
        if (description != null && _described.Add(description)) Speech.Say(description, interrupt: false);
    }

    private static string RoomName() =>
        WorldTables.Room(_scene, CameraName()) ?? WorldText.RoomFromCamera(CameraName()) ?? WorldTables.Area(_scene);

    private static void Refresh()
    {
        IntPtr? current = _scanIndex >= 0 && _scanIndex < _scan.Count ? _scan[_scanIndex].Ptr : null;
        _hotspots.Clear();
        _names.Clear();
        var (minX, maxX) = RoomRange();
        var py = KickStarter.player.transform.position.y;
        var (minY, maxY) = TopDownAudio.IsScene(_scene) ? RoomRangeY() : (py - LevelHeight, py + LevelHeight);
        foreach (var h in UnityEngine.Object.FindObjectsOfType<Hotspot>())
        {
            if (h == null || !h.gameObject.activeInHierarchy) continue;
            if (!h.IsOn() && !TempleStealth.IsGuardedDoor(h)) continue; // a guarded doorway stays listed, "blocked"
            if (Y(h) < minY || Y(h) > maxY) continue;
            var x = X(h);
            if (x < minX || x > maxX) continue;
            if (Name(h).Length > 0) _hotspots.Add(h);
        }
        _hotspots.Sort((a, b) => X(a).CompareTo(X(b)));

        // Several things with the same name in one room are numbered left to right.
        foreach (var group in _hotspots.GroupBy(Name))
        {
            var n = 0;
            var many = group.Count() > 1;
            foreach (var h in group) _names[h.Pointer] = many ? WorldText.Numbered(group.Key, ++n) : group.Key;
        }

        _scan.Clear();
        foreach (var h in _hotspots) _scan.Add(new ScanItem { Ptr = h.Pointer, X = X(h), Y = Y(h), Z = Centre(h).z, Hotspot = h });
        foreach (var t in Triggers.Collect())
            if (t.Y >= minY && t.Y <= maxY && t.X >= minX && t.X <= maxX)
                _scan.Add(new ScanItem { Ptr = t.Trigger.Pointer, X = t.X, Y = t.Y, Z = t.Z, Label = t.Name });
        _scan.Sort((a, b) => a.X.CompareTo(b.X));

        // Keep the scan position on the same thing when the list changes around it.
        _scanIndex = current == null ? -1 : _scan.FindIndex(i => i.Ptr == current);
    }

    /// <summary>
    /// The x range the current camera can show: a locked camera shows one screen, a limited
    /// one its limits plus half a screen either side. Anything else is unbounded.
    /// </summary>
    private static (float, float) RoomRange()
    {
        if (WorldTables.Bounds(_scene, CameraName()) is { } b) return (b.Min, b.Max);
        var cam2d = KickStarter.mainCamera?.attachedCamera?.TryCast<GameCamera2D>();
        if (cam2d == null) return (float.MinValue, float.MaxValue);
        var unityCam = KickStarter.CameraMain;
        var half = unityCam != null && unityCam.orthographic ? unityCam.orthographicSize * unityCam.aspect : FallbackHalfWidth;
        var cx = cam2d.transform.position.x;
        if (cam2d.lockHorizontal) return (cx - half, cx + half);
        if (cam2d.limitHorizontal)
        {
            var lo = cam2d.constrainHorizontal.x - half;
            var hi = cam2d.constrainHorizontal.y + half;
            // Only trust the limits if they contain where the camera actually is.
            if (cx >= lo && cx <= hi) return (lo, hi);
        }
        return (float.MinValue, float.MaxValue);
    }

    /// <summary>The y range the current camera can show, for top-down games whose rooms are stacked closely.</summary>
    private static (float, float) RoomRangeY()
    {
        var cam2d = KickStarter.mainCamera?.attachedCamera?.TryCast<GameCamera2D>();
        var unityCam = KickStarter.CameraMain;
        var half = unityCam != null && unityCam.orthographic ? unityCam.orthographicSize : 1.8f;
        if (cam2d == null) return (float.MinValue, float.MaxValue);
        var cy = cam2d.transform.position.y;
        if (cam2d.lockVertical) return (cy - half, cy + half);
        if (cam2d.limitVertical)
        {
            var lo = cam2d.constrainVertical.x - half;
            var hi = cam2d.constrainVertical.y + half;
            if (cy >= lo && cy <= hi) return (lo, hi);
        }
        return (cy - half * 1.5f, cy + half * 1.5f);
    }

    /// <summary>Where the item last picked in the scan is, for the top-down beacon; null when none.</summary>
    internal static (float X, float Y)? ScanTarget =>
        _scanIndex >= 0 && _scanIndex < _scan.Count ? (_scan[_scanIndex].X, _scan[_scanIndex].Y) : null;

    private static void CheckActive()
    {
        var h = KickStarter.playerInteraction?.GetActiveHotspot();
        var ptr = h?.Pointer ?? IntPtr.Zero;
        if (ptr == _active) return;
        _active = ptr;
        if (h == null) return;

        var name = DisplayName(h);
        Log.Debug("World", $"active {h.gameObject.name} -> '{name}'");
        if (name.Length > 0) Speech.Say(name);
    }

    private static void Scan(int delta)
    {
        if (_scan.Count == 0) { Speech.Say(Strings.NothingHere); return; }
        if (_scanIndex < 0) _scanIndex = NearestIndex(); // first press starts at the nearest thing
        else _scanIndex = Math.Clamp(_scanIndex + delta, 0, _scan.Count - 1);

        var item = _scan[_scanIndex];
        if (item.Label == null && item.Hotspot == null) return; // object destroyed since the last refresh
        var name = item.Hotspot != null ? DisplayName(item.Hotspot) : item.Label;
        var pos = KickStarter.player.transform.position;
        var dx = item.X - pos.x;
        var where = TopDownAudio.IsScene(_scene) ? TopDownLogic.Direction(dx, item.Y - pos.y)
            // Depth only means something in the 3D areas; flat scenes keep objects at odd depths.
            : Is3D ? WorldText.Direction(dx, item.Z - pos.z, Settings.StepSize) : WorldText.Direction(dx, Settings.StepSize);
        Speech.Say($"{name}, {where}");
    }

    // The 3D areas, where the game expects things to be clicked from a distance with the mouse.
    private static bool Is3D => _scene is "05_forest" or "05_endless_4_3D";

    /// <summary>End, in a 3D area: use (or look at) the object last picked in the scan, as a click would.</summary>
    private static void UseScanned()
    {
        if (KickStarter.stateHandler?.gameState != GameState.Normal) return;
        if (_scanIndex < 0 || _scanIndex >= _scan.Count || _scan[_scanIndex].Hotspot == null)
        {
            Speech.Say(Strings.ScanFirst);
            return;
        }
        var h = _scan[_scanIndex].Hotspot;
        if (h == null || !h.IsOn()) return;
        Log.Info("World", $"using {h.gameObject.name} from the scan");
        if (h.GetFirstUseButton() != null) h.RunUseInteraction();
        else h.RunExamineInteraction();
    }

    private static int NearestIndex()
    {
        var px = KickStarter.player.transform.position.x;
        var best = 0;
        for (var i = 1; i < _scan.Count; i++)
            if (Math.Abs(_scan[i].X - px) < Math.Abs(_scan[best].X - px)) best = i;
        return best;
    }

    private static float _lastX, _stuckSince;
    private static bool _edgeSaid;

    /// <summary>Says "edge" once when the player keeps walking but no longer moves.</summary>
    private static void CheckEdge()
    {
        var x = KickStarter.player.transform.position.x;
        var pushing = Math.Abs(Input.GetAxisRaw("Horizontal")) > 0.5f
                      && KickStarter.stateHandler?.gameState == GameState.Normal;
        if (!pushing || Math.Abs(x - _lastX) > 0.01f)
        {
            _stuckSince = Time.unscaledTime;
            if (Math.Abs(x - _lastX) > 0.01f) _edgeSaid = false;
        }
        else if (!_edgeSaid && Time.unscaledTime - _stuckSince > 0.4f)
        {
            _edgeSaid = true;
            Speech.Say(Strings.Edge);
        }
        _lastX = x;
    }

    private static void DebugSnapshots()
    {
        // Development aid: a screen dump per area, and per camera/walkable area within it.
        if (!Settings.DebugLog) return;
        var view = $"{CameraName()}|{NavMeshName()}";
        if (view != _lastView)
        {
            Log.Debug("World", $"view {view}");
            _lastView = view;
            _autoDumpAt = Time.unscaledTime + 1.5f;
        }
        if (_autoDumpAt > 0 && Time.unscaledTime >= _autoDumpAt)
        {
            _autoDumpAt = 0;
            var file = $"{_scene}__{CameraName()}__{NavMeshName()}.txt";
            UiDump.Write(Path.Combine(Log.Dir, "scenes", string.Join("_", file.Split(Path.GetInvalidFileNameChars()))));
        }
    }

    internal static string CameraName() => KickStarter.mainCamera?.attachedCamera?.gameObject.name ?? "<none>";

    internal static string NavMeshName() => KickStarter.sceneSettings?.navMesh?.gameObject.name ?? "<none>";

    /// <summary>The name as spoken in this room - numbered if it shares its name with another.</summary>
    private static string DisplayName(Hotspot h)
    {
        var name = _names.TryGetValue(h.Pointer, out var n) ? n : Name(h);
        var state = Puzzles.For(h) ?? TempleStealth.For(h);
        if (state != null) name = $"{name}, {state}";
        var hint = ItemHints.For(h);
        return hint == null ? name : $"{name}, {hint}";
    }

    internal static string Name(Hotspot h)
    {
        var name = WorldText.HotspotName(WorldTables.Hotspot(_scene, h.gameObject.name, X(h)), h.gameObject.name, h.GetName(Options.GetLanguage()));
        if (name.Length > 0) return name;
        // Episode 5's hidden hexagons have neither a name nor a named script; one per scene, by colour.
        if (HexColours.TryGetValue(_scene, out var colour) && OpensMenu(h, "HexCU")) return string.Format(Strings.Hexagon, Loc.T(colour));
        // Objects the game left nameless are still usable: name them from the script they run.
        return WorldText.NameFromScript(ScriptName(h));
    }

    // Which hexagon each scene holds (from hexCU_open).
    private static readonly Dictionary<string, string> HexColours = new()
    {
        ["05_cemetery"] = "black", ["05_house1"] = "blue", ["05_temple1"] = "white",
        ["05_alt_House"] = "purple", ["05_forest"] = "green", ["05_caveEnt"] = "red",
    };

    private static readonly Dictionary<IntPtr, bool> _opensMenu = new();

    /// <summary>Whether using or looking at the object turns on the named menu.</summary>
    private static bool OpensMenu(Hotspot h, string menu)
    {
        if (_opensMenu.TryGetValue(h.Pointer, out var known)) return known;
        var found = false;
        try
        {
            var buttons = new List<Il2CppAC.Button>();
            for (var i = 0; h.useButtons != null && i < h.useButtons.Count; i++) buttons.Add(h.useButtons[i]);
            buttons.Add(h.useButton);
            buttons.Add(h.lookButton);
            foreach (var b in buttons)
            {
                var actions = b?.interaction != null ? b.interaction.actions : b?.assetFile?.actions;
                for (var i = 0; !found && actions != null && i < actions.Count; i++)
                {
                    var m = actions[i]?.TryCast<ActionMenuState>();
                    found = m != null && m.changeType == ActionMenuState.MenuChangeType.TurnOnMenu && m.menuToChange == menu;
                }
            }
        }
        catch (Exception ex) { Log.Once("WorldHandler.OpensMenu", ex); }
        if (_opensMenu.Count > 512) _opensMenu.Clear();
        return _opensMenu[h.Pointer] = found;
    }

    /// <summary>The name of the first script an object runs when used (or looked at).</summary>
    private static string ScriptName(Hotspot h)
    {
        try
        {
            var buttons = h.useButtons;
            for (var i = 0; buttons != null && i < buttons.Count; i++)
            {
                var n = ButtonScript(buttons[i]);
                if (n != null) return n;
            }
            return ButtonScript(h.useButton) ?? ButtonScript(h.lookButton) ?? "";
        }
        catch { return ""; }
    }

    private static string ButtonScript(Il2CppAC.Button b)
    {
        if (b == null || b.isDisabled) return null;
        if (b.interaction != null) return b.interaction.gameObject.name;
        if (b.assetFile != null) return b.assetFile.name;
        return null;
    }

    /// <summary>The object's x: its collider's centre where it has one, else its transform.</summary>
    internal static float X(Hotspot h) => Centre(h).x;

    internal static float Y(Hotspot h) => Centre(h).y;

    internal static Vector3 Centre(Hotspot h)
    {
        var c2 = h.GetComponent<Collider2D>();
        if (c2 != null) return c2.bounds.center;
        var c3 = h.GetComponent<Collider>();
        if (c3 != null) return c3.bounds.center;
        return h.transform.position;
    }
}
