using SallyFaceAccess;
using Xunit;

public class TriggerLogicTests
{
    [Theory]
    [InlineData("Trigger_Eat", true)]
    [InlineData("Trigger_Kill", true)]
    [InlineData("hurtBox", true)]
    [InlineData("EatBox", true)]
    [InlineData("deathBox", true)]
    [InlineData("deathTrigger", true)]
    [InlineData("autoKillTriggerOff_E", false)]
    [InlineData("doorFalls", false)]
    [InlineData(null, false)]
    public void EnemyBoxesAreRecognised(string name, bool expected) => Assert.Equal(expected, TriggerLogic.IsEnemyBox(name));
}
