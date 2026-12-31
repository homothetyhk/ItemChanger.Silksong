using Benchwarp;
using Benchwarp.Benches;
using Benchwarp.Data;
using ItemChanger.Silksong.Modules.ReturnToAct2;
using PrepatcherPlugin;

namespace ItemChangerTesting.ModuleTests;

internal class ReturnToAct2Test : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.ModuleTests,
        MenuName = "Return To Act 2",
        MenuDescription = "Tests ReturnToAct2Module Act 3 transitions, snapshot/restore, and Songclave tablet.",
        Revision = 2026123000,
    };

    public override void Setup(TestArgs args)
    {
        StartAt(BaseBenchList.Songclave);
        Modules.Add<ReturnToAct2Module>();
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Start Act 3", EnterAct3);
        yield return ("Reload Songclave", ReloadSongclave);
        yield return ("Return To Act 2 (No Warp)", () => Modules.Get<ReturnToAct2Module>()?.ReturnToAct2(transitionToScene: false));
        yield return ("Return To Act 2 (With Warp)", () => Modules.Get<ReturnToAct2Module>()?.ReturnToAct2(transitionToScene: true));
    }

    private void EnterAct3()
    {
        GameManager gm = GameManager.instance;
        gm.StartBlackThreadWorld();
        gm.StartAct3();
        StartAct3();
    }

    private void ReloadSongclave()
    {
        if (Modules.Get<ReturnToAct2Module>() is not { } mod) return;
        RespawnInfo target = PlayerDataAccess.blackThreadWorld
            ? mod.GetInteractableRespawnInfo()
            : BaseBenchList.Songclave.RespawnInfo.GetRespawnInfo();
        target.SetRespawn();
        ChangeScene.WarpToRespawn();
    }
}
