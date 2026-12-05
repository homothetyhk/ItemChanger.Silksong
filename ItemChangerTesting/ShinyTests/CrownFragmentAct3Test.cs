namespace ItemChangerTesting.ShinyTests;

internal class CrownFragmentAct3Test : CrownFragmentTest
{
    protected override string MenuName => "Crown Fragment (Act 3)";

    protected override string MenuDescription => "Tests the Crown Fragment drop from Skull Tyrant in Act 3.";

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        StartAct3();
    }
}
