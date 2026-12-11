namespace SallyFaceAccess;

/// <summary>
/// The dream hospital's door maze (lvl01, Episode 1): twelve doors named doorA..doorH and
/// doorM..doorP, three halls of four. The plates show different letters per language - the right
/// doors (D, O, G) spell the language's word for dog: HUND, CHIEN, CÃO, PIES, ПЁС, CANE, PERRO.
/// Chinese, Japanese and Korean keep the English plates.
/// Pure logic - no Unity types - so it is unit tested.
/// </summary>
internal static class DoorLetters
{
    private static readonly string Doors = "ABCDMNOPEFGH";

    // Per language, the plate on each door in the order of Doors.
    private static readonly Dictionary<string, string[]> Plates = new()
    {
        ["de"] = new[] { "HA", "HI", "HO", "HU", "L", "M", "N", "O", "B", "C", "D", "E" },
        ["fr"] = new[] { "A", "E", "F", "C", "MI", "NI", "HI", "PI", "DE", "NF", "EN", "TO" },
        ["pt-BR"] = new[] { "D", "A", "B", "C", "C", "B", "A", "D", "M", "N", "O", "P" },
        ["pl"] = new[] { "M", "N", "O", "P", "CI", "ID", "IE", "IO", "P", "R", "S", "T" },
        ["ru"] = new[] { "М", "Н", "О", "П", "Д", "Е", "Ё", "Ж", "П", "Р", "С", "Т" },
        ["it"] = new[] { "Z", "A", "B", "C", "AL", "AM", "AN", "AO", "G", "F", "E", "D" },
        ["es"] = new[] { "S", "R", "Q", "P", "OR", "IR", "ER", "AR", "RE", "RI", "RO", "RU" },
    };

    /// <summary>The letters on a door's plate ("doorD" in German -> "HU"), or null if it is not a maze door.</summary>
    public static string Shown(string language, string objectName)
    {
        if (objectName == null || objectName.Length != 5 || !objectName.StartsWith("door")) return null;
        var i = Doors.IndexOf(objectName[4]);
        if (i < 0) return null;
        return Plates.TryGetValue(language ?? "en", out var plates) ? plates[i] : objectName[4].ToString();
    }
}
