using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class MooshkaJudgeLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Mooshka Spool (Judge)",
        MenuDescription = "Tests Mooshka's Silk Spool reward in Blasted Steps with various items and persistence.",
        Revision = 2026123000,
    };

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Coral_Judge_Arena, PrimitiveGateNames.left1);
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Spool_Fragment__Flea_Caravan)!.Wrap()
            .WithVariousItems()
            .WithAllPersistent());
    }

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        PlayerDataAccess.defeatedLastJudge = true;
        PlayerDataAccess.MetCaravanTroupeLeader = true;
        PlayerDataAccess.MetCaravanTroupeLeaderJudge = false;
        PlayerDataAccess.CaravanTroupeLeaderCanLeaveJudge = false;
        PlayerDataAccess.CaravanTroupeLocation = GlobalEnums.CaravanTroupeLocations.CoralJudge;
        MooshkaTestHelpers.SetVanillaFleaCount(12);
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Set 22 Fleas + Can Leave Judge", () =>
        {
            MooshkaTestHelpers.SetVanillaFleaCount(22);
            PlayerDataAccess.CaravanTroupeLeaderCanLeaveJudge = true;
        });
        yield return ("Refresh Persistent Items", () =>
            MooshkaTestHelpers.RefreshPersistentItems(Profile, LocationNames.Spool_Fragment__Flea_Caravan));
    }
}
