namespace SallyFaceAccess;

/// <summary>
/// The tester's toolbox's ready-made spots: a scene, and the story state it needs so its feature
/// works when loaded straight from the title screen. Variable 32 is the episode, 15 each
/// episode's progress. Before each spot the puzzle scratch variables (17, 33-43) are cleared.
/// </summary>
internal static class TestSpots
{
    public sealed record Spot(string Name, string Scene, string Note)
    {
        public (int Id, int Value)[] Vars { get; init; } = Array.Empty<(int, int)>();
        /// <summary>AC player ID to switch to before loading, or -1 to leave it to the scene.</summary>
        public int Player { get; init; } = -1;
        /// <summary>Items for the player, before loading; an ID listed twice is given twice.</summary>
        public int[] Items { get; init; } = Array.Empty<int>();
        /// <summary>Set a moment after the scene has loaded, once its start scripts have run.</summary>
        public (int Id, int Value)[] AfterVars { get; init; } = Array.Empty<(int, int)>();
        public int[] AfterItems { get; init; } = Array.Empty<int>();
        public bool UnlockR { get; init; }
    }

    private static (int, int)[] V(params (int, int)[] v) => v;
    private static (int, int)[] Range(int from, int to, int value) => Enumerable.Range(from, to - from + 1).Select(i => (i, value)).ToArray();

    public static readonly Spot[] All =
    {
        // Episode 1
        new("Door letter maze", "lvl01", "first dream, the hospital doors") { Vars = V((32, 1)) },
        new("Pass Code keypad", "lvl03", "dream keypad, at x 12") { Vars = V((32, 1)) },

        // Episode 2
        new("Puzzle box", "02_puzzleBox", "the box close up") { Vars = V((32, 2), (41, 1), (42, 4), (43, 4)), Items = new[] { 12 } },
        new("Super Gear Boy", "02_sgb", "all chapters open") { Vars = V((32, 2)).Concat(Range(33, 40, 3)).ToArray() },

        // Episode 3
        new("White Room chase", "03_intro", "levers, signs and the monster") { Vars = V((32, 3)) },
        new("Timed number panels", "03_intro2", "after the White Room") { Vars = V((32, 3)) },
        new("Packerton's desk", "03_schoolPackerton", "the desk is at x 5") { Vars = V((32, 3), (15, 4), (33, 1), (34, 1), (35, 1), (36, 1)) },
        new("Packerton's freezer", "03_201", "bedroom 2 door at x 26, freezer at x 41") { Vars = V((32, 3), (15, 10), (33, 1), (34, 1), (35, 1), (36, 1)), Items = new[] { 29 } },
        new("Dad's computer", "03_402", "the computer at x 50") { Vars = V((32, 3)) },
        new("Clumpy", "03_clumpy", "the arcade game on Larry's TV") { Vars = V((32, 3)) },
        new("Cult switch room, Larry", "03_cult_L2", "floor switches, as Larry") { Vars = V((32, 3)), Player = 17, Items = new[] { 33, 34, 35 } },
        new("Cult switch room, Sal", "03_cult_S2", "floor switches, as Sal") { Vars = V((32, 3), (40, 77)) },

        // Episode 4
        new("Guitar lesson", "04_treeHouseDark", "Todd's guitar notes") { Vars = V((32, 4), (15, 3), (81, 0), (82, 0), (83, 0), (84, 0)), Player = 21 },
        new("Pass Code 2 keypad", "04_201", "the keypad at x 4") { Vars = V((32, 4), (33, 2)), Player = 21 },
        new("Shed keypad, Episode 4", "04_house_Backyard", "the shed at x 5") { Vars = V((32, 4), (15, 0)), Player = 21 },

        // Episode 5
        new("Shed keypad, Episode 5", "05_house1_Backyard", "the shed at x 5") { Vars = V((32, 5), (15, 0)), Player = 24 },
        new("Toon Code keypad", "05_alt_House", "Todd's room door at x -6") { Vars = V((32, 5), (15, 7)), AfterVars = V((84, 1)) },
        new("Clay's safe", "05_lab", "look at the safe, x 2") { Vars = V((32, 5)), Player = 37 },
        new("Temple stealth and map", "05_temple1", "C-4, detonator and map given") { Vars = V((32, 5), (15, 5), (1, 1)), AfterItems = new[] { 56, 56, 56, 56, 57, 58 }, AfterVars = V((33, 0), (34, 0), (35, 0), (36, 0)) },
        new("Temple centre, the arm", "05_temple2_center", "three arm hits") { Vars = V((32, 5), (15, 14)) },
        new("Temple centre, the shadows", "05_temple2_center", "seven shadow kills") { Vars = V((32, 5), (15, 16)) },
        new("Temple other side, the shadows", "05_templeOS_center", "six shadow kills") { Vars = V((32, 5), (15, 15)), AfterItems = new[] { 49 }, UnlockR = true },
        new("Blob arena", "05_32_field", "fourteen blobs") { Vars = V((32, 5), (15, 16)) },
        new("Giant arms", "05_32_boss", "the arms and blobs") { Vars = V((32, 5), (15, 16)) },
        new("Endless One", "05_endless_3_B", "the three mouths") { Vars = V((32, 5)) },
        new("Endless tentacles", "05_endless_4_3D", "3D fight") { Vars = V((32, 5)) },
        new("Endless cartoon eyes", "05_endless_5_Toon", "the eyes") { Vars = V((32, 5)) },
        new("Endless void orbs", "05_endless_6_void", "the orbs") { Vars = V((32, 5)) },
    };
}
