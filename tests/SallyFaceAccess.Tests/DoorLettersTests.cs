using SallyFaceAccess;
using Xunit;

public class DoorLettersTests
{
    [Theory]
    [InlineData("en", "doorD", "D")]
    [InlineData("ja", "doorO", "O")]
    [InlineData("de", "doorD", "HU")]
    [InlineData("ru", "doorO", "Ё")]
    [InlineData("es", "doorG", "RO")]
    [InlineData("fr", "doorO", "HI")]
    [InlineData("en", "doorway", null)]
    [InlineData("en", "doorZ", null)]
    public void PlatesFollowTheLanguage(string lang, string obj, string expected) => Assert.Equal(expected, DoorLetters.Shown(lang, obj));

    [Theory]
    [InlineData("de", "HUND")]
    [InlineData("fr", "CHIEN")]
    [InlineData("pl", "PIES")]
    [InlineData("it", "CANE")]
    [InlineData("es", "PERRO")]
    public void RightDoorsSpellDog(string lang, string word) =>
        Assert.Equal(word, DoorLetters.Shown(lang, "doorD") + DoorLetters.Shown(lang, "doorO") + DoorLetters.Shown(lang, "doorG"));
}
