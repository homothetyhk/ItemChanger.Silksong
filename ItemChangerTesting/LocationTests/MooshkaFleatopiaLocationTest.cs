using Benchwarp.Data;
using GlobalSettings;
using ItemChanger.Silksong.RawData;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class MooshkaFleatopiaLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Mooshka Fleatopia",
        MenuDescription = "Tests Mooshka's Tool Pouch (22 fleas) and Egg of Flealia (30 fleas) rewards in Fleatopia with various items and persistence.",
        Revision = 2026123000,
    };

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Aqueduct_05, PrimitiveGateNames.left1);
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Tool_Pouch__Mooshka)!.Wrap()
            .WithVariousItems()
            .WithAllPersistent());
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Egg_of_Flealia)!.Wrap()
            .WithVariousItems()
            .WithAllPersistent());
    }

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        PlayerDataAccess.MetCaravanTroupeLeader = true;
        PlayerDataAccess.MetCaravanTroupeLeaderJudge = true;
        PlayerDataAccess.CaravanTroupeLocation = GlobalEnums.CaravanTroupeLocations.Aqueduct;
        PlayerDataAccess.FleaGamesCanStart = false;
        PlayerDataAccess.FleaGamesStarted = false;
        // Start at 22 fleas so Tool Pouch is granted without prematurely granting Egg of Flealia.
        MooshkaTestHelpers.SetVanillaFleaCount(22);
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Rescue All 30 Fleas", () =>
            MooshkaTestHelpers.SetVanillaFleaCount(MooshkaTestHelpers.VanillaFleaPDBools.Length));
        yield return ("Unlock Vanilla Egg of Flealia", () =>
            Gameplay.FleaCharmTool.Unlock());
        yield return ("Refresh Persistent Items", () =>
            MooshkaTestHelpers.RefreshPersistentItems(Profile, LocationNames.Tool_Pouch__Mooshka, LocationNames.Egg_of_Flealia));
    }
}
