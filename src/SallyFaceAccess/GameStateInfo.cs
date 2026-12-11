using Il2CppAC;

namespace SallyFaceAccess;

/// <summary>Shared checks on Adventure Creator's game state.</summary>
internal static class GameStateInfo
{
    /// <summary>The pause menu or a game-over menu is up.</summary>
    public static bool Paused => KickStarter.stateHandler?.gameState == GameState.Paused;

    /// <summary>Free play: no menu, cutscene or conversation.</summary>
    public static bool Normal => KickStarter.stateHandler?.gameState == GameState.Normal;

    /// <summary>Paused: silence every positional loop and report true so the caller stops.</summary>
    public static bool SilenceIfPaused()
    {
        if (!Paused) return false;
        ToneEngine.StopLoops();
        return true;
    }
}
