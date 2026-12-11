using System.Text.RegularExpressions;

namespace SallyFaceAccess;

/// <summary>
/// Kinds of trigger zones by their names. Pure logic - no Unity types - so it is unit tested.
/// </summary>
internal static class TriggerLogic
{
    // Boxes that ride on enemies or on Sal: bites and hits in the fights (temple "Trigger_Eat"/
    // "Trigger_Kill", "hurtBox"/"hitBox", the Endless "eatBox"/"deathBox"), the White Room
    // monster's "deathTrigger". The enemy hums cover them; as scan entries they would read
    // "something happens here" and invite the player in.
    private static readonly Regex EnemyBox = new(@"^(Trigger_(Eat|Kill)|hurtBox|hitBox|eatBox|deathBox|deathTrigger)$", RegexOptions.IgnoreCase);

    public static bool IsEnemyBox(string obj) => obj != null && EnemyBox.IsMatch(obj.Trim());
}
