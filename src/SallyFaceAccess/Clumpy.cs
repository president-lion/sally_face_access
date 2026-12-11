using Il2CppAC;
using UnityEngine;

namespace SallyFaceAccess;

/// <summary>
/// The Clumpy game on Larry's TV (03_clumpy, Episode 3). Clumpy flies freely; bugs
/// ("enemy1".."enemy8") fly in from the right along lanes, some diagonally, and R swings his spear.
/// A bug touching him costs one heart (the big ones two); variable 41 holds the hearts, 42 the
/// score, and the game is won past 999.
///
/// Each bug hums from where it is: stereo for left and right, pitch for above and below (higher
/// = above Clumpy), louder as it comes closer. A chirp says one is level with Clumpy and close
/// enough to strike. Hearts and score are spoken as they change. Delete toggles auto strike.
/// </summary>
internal static class Clumpy
{
    private const int Count = 8;
    private const float Lane = 0.3f;        // vertical gap that still counts as level with Clumpy
    private const float StrikeAhead = 1.2f;  // how far ahead a level bug gets the chirp
    private static bool _active;
    private static readonly Transform[] _bugs = new Transform[Count];
    private static readonly bool[] _level = new bool[Count];
    private static float _nextGather;
    private static int _hearts = -1, _score = -1;

    public static void OnSceneLoaded(string scene)
    {
        if (_active) ToneEngine.StopLoops();
        _active = scene == "03_clumpy";
        Array.Clear(_bugs);
        Array.Clear(_level);
        _nextGather = 0;
        _hearts = _score = -1;
    }

    public static void Tick()
    {
        if (!_active || KickStarter.player == null) return;
        if (GameStateInfo.SilenceIfPaused()) return;
        if (Time.unscaledTime >= _nextGather)
        {
            _nextGather = Time.unscaledTime + 1f;
            for (var i = 0; i < Count; i++)
                if (_bugs[i] == null) _bugs[i] = GameObject.Find($"enemy{i + 1}")?.transform;
        }
        if (Input.GetKeyDown(KeyCode.Delete)) Arena.ToggleAutoStrike();

        var p = KickStarter.player.transform.position;
        var live = new List<(int I, float Dist)>();
        for (var i = 0; i < Count; i++)
        {
            var b = _bugs[i];
            if (b == null || !b.gameObject.activeInHierarchy) { _level[i] = false; continue; }
            var d = b.position - p;
            // Gone past Clumpy to the left: no longer a threat.
            if (d.x < -1f) { _level[i] = false; continue; }
            live.Add((i, new Vector2(d.x, d.y).magnitude));
        }
        live.Sort((a, b) => a.Dist.CompareTo(b.Dist));

        var inReach = false;
        for (var v = 0; v < 6; v++)
        {
            if (v >= live.Count) { ToneEngine.Loop(v, ToneEngine.Cue.Hum, default); continue; }
            var i = live[v].I;
            var d = _bugs[i].position - p;
            ToneEngine.Loop(v, ToneEngine.Cue.Hum, Place(d.x, d.y), 0.8f);
            var level = Math.Abs(d.y) < Lane && d.x > -0.3f && d.x < StrikeAhead;
            if (level && !_level[i]) ToneEngine.Play(ToneEngine.Cue.Chirp, new TopDownLogic.Placement(0f, 1.3f, 1f));
            _level[i] = level;
            if (level && d.x < 0.8f) inReach = true;
        }
        if (Arena.AutoStrikeOn && inReach) Arena.AutoStrike("Attack");

        var hearts = GlobalVariables.GetVariable(41)?.IntegerValue ?? 0;
        if (_hearts >= 0 && hearts < _hearts && hearts > 0) Speech.Say(string.Format(Strings.Hearts, hearts), interrupt: true);
        _hearts = hearts;
        var score = GlobalVariables.GetVariable(42)?.IntegerValue ?? 0;
        if (_score >= 0 && score > _score) Speech.Say(string.Format(Strings.Score, score), interrupt: false);
        _score = score;
    }

    /// <summary>The play area is about 5 wide and 3.4 high: pan over the width, a clear pitch step per lane.</summary>
    internal static TopDownLogic.Placement Place(float dx, float dy)
    {
        var pan = Math.Clamp(dx / 3f, -1f, 1f);
        var pitch = 1f + Math.Clamp(dy / 2.5f, -1f, 1f) * 0.6f;
        var near = Math.Clamp(1f - Math.Abs(dx) / 8f, 0.15f, 1f);
        return new TopDownLogic.Placement(pan, pitch, near * near);
    }
}
