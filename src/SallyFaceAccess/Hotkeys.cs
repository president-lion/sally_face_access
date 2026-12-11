using UnityEngine;

namespace SallyFaceAccess;

/// <summary>
/// The mod's own keys. F-keys are used because the game binds letters, arrows and Escape
/// (and F12, to its demo reset). Room-scan keys live in WorldHandler.
///   F3   repeat the last line
///   Ctrl stop speech
///   F10  write screen.txt (what is on screen now)          } with DebugLog on only
///   F11  write the text dump                                }
/// </summary>
internal static class Hotkeys
{
    public static void Tick()
    {
        if (Input.GetKeyDown(KeyCode.F3)) Speech.Repeat();

        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl)) Speech.Stop();

        // The dump keys are development aids, live only with DebugLog on.
        if (!Settings.DebugLog) return;

        if (Input.GetKeyDown(KeyCode.F10))
        {
            UiDump.Write();
            Speech.Say(Strings.UiDumpWritten);
        }

        if (Input.GetKeyDown(KeyCode.F11) && TextDump.Ready)
        {
            TextDump.WriteAll();
            AssetDump.Write();
            Speech.Say(Strings.DumpWritten);
        }
    }
}
