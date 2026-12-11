using Il2CppAC;
using UnityEngine;

namespace SallyFaceAccess;

/// <summary>
/// Puzzles kept only in variables and pictures, read as they change:
///
/// 03_intro, the White Room chase: four signs (variables 33-36: 1 top, 2 middle, 3 bottom), each
/// moved by an up lever (the left one) and a down lever. The monster ("camMONSTER") hums from
/// behind, louder as it gains on Sal.
///
/// 03_intro2: six keypad panels (variables 33-38) typed into while running, against a 119 second
/// timer ("setTimer"); each entry is read back and the time left is called out.
///
/// 04_treeHouseDark: Todd's guitar lesson; each of the 12 notes (variable = 6 once played) is
/// counted, and the last few still to play are named.
/// </summary>
internal static class StoryPuzzles
{
    private static string _scene;
    private static int[] _vars = Array.Empty<int>();
    private static int[] _last = Array.Empty<int>();
    private static Transform _monster;
    private static float _nextFind;
    private static float _timerStart = -1f;
    private static int _lastCall;
    private static float _settleUntil;

    // Guitar note 1..12 -> its variable (see PuzzleText.GuitarNote for the keys).
    private static readonly int[] NoteVars = { 33, 37, 81, 36, 40, 84, 35, 39, 83, 34, 38, 82 };
    private const float TimerLength = 119f;
    private static readonly int[] Calls = { 90, 60, 30, 20, 10 };

    public static void OnSceneLoaded(string scene)
    {
        if (_scene == "03_intro") ToneEngine.StopLoops();
        _scene = scene;
        _vars = scene switch
        {
            "03_intro" => new[] { 33, 34, 35, 36 },
            "03_intro2" => new[] { 33, 34, 35, 36, 37, 38 },
            "04_treeHouseDark" => NoteVars,
            _ => Array.Empty<int>(),
        };
        _last = Enumerable.Repeat(int.MinValue, _vars.Length).ToArray();
        _monster = null;
        _nextFind = 0;
        _timerStart = -1f;
        _lastCall = int.MaxValue;
        // The scene's opening scripts reset these variables; only later changes are the player's.
        _settleUntil = Time.unscaledTime + 3f;
    }

    public static void Tick()
    {
        if (_vars.Length == 0 || KickStarter.runtimeVariables == null) return;
        if (GameStateInfo.SilenceIfPaused()) return;
        for (var i = 0; i < _vars.Length; i++)
        {
            var v = GlobalVariables.GetVariable(_vars[i])?.IntegerValue ?? 0;
            var was = _last[i];
            _last[i] = v;
            if (was == int.MinValue || v == was) continue; // the first look only learns the values
            if (v == 0 && Time.unscaledTime < _settleUntil) continue; // the opening reset
            Changed(i, v);
        }
        if (_scene == "03_intro") Monster();
        if (_scene == "03_intro2") Timer();
    }

    private static void Changed(int i, int v)
    {
        switch (_scene)
        {
            case "03_intro":
                Speech.Say(string.Format(Strings.SignAt, i + 1, PuzzleText.SignHeight(v)), interrupt: true);
                break;
            case "03_intro2":
                // Variable 38 is the first panel Sal meets, 33 the last.
                Speech.Say(string.Format(Strings.PanelEntry, 6 - i, MenuStates.DigitsEntry(v)), interrupt: true);
                break;
            case "04_treeHouseDark":
                if (v != 6) break;
                var left = Enumerable.Range(0, NoteVars.Length).Where(n => _last[n] != 6).ToList();
                if (left.Count == 0) break;
                var say = string.Format(Strings.NotesLeft, left.Count);
                if (left.Count <= 4) say += ": " + string.Join("; ", left.Select(n => PuzzleText.GuitarNote(n + 1)));
                Speech.Say(say, interrupt: false);
                break;
        }
    }

    private static void Monster()
    {
        if (_monster == null && Time.unscaledTime >= _nextFind)
        {
            _nextFind = Time.unscaledTime + 1f;
            _monster = GameObject.Find("camMONSTER")?.transform;
        }
        var player = KickStarter.player;
        if (_monster == null || player == null || !_monster.gameObject.activeInHierarchy) { ToneEngine.Loop(0, ToneEngine.Cue.Hum, default); return; }
        var dx = _monster.position.x - player.transform.position.x;
        // The chase covers about 70 units; past that the monster is silent.
        ToneEngine.Loop(0, ToneEngine.Cue.Hum, TopDownLogic.Place(dx, 0f, 70f), 1f);
    }

    private static void Timer()
    {
        var running = false;
        var lists = KickStarter.actionListManager?.activeLists;
        for (var i = 0; lists != null && i < lists.Count; i++)
        {
            var a = lists[i];
            if (a != null && a.IsRunning() && a.actionList != null && a.actionList.gameObject.name == "setTimer") { running = true; break; }
        }
        if (!running) { _timerStart = -1f; _lastCall = int.MaxValue; return; }
        if (_timerStart < 0) _timerStart = Time.time;
        var left = (int)Math.Ceiling(TimerLength - (Time.time - _timerStart));
        foreach (var c in Calls)
            if (left <= c && _lastCall > c)
            {
                _lastCall = c;
                Speech.Say(string.Format(Strings.SecondsLeft, c), interrupt: false);
                break;
            }
    }
}
