using Benchwarp.Data;
using ItemChanger.Extensions;
using ItemChanger.Items;
using ItemChanger.Silksong.RawData;
using PrepatcherPlugin;
using UnityEngine.SceneManagement;

namespace ItemChangerTesting.LocationTests;

internal class FestivalOfTheFleaTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Festival of the Flea locations",
        MenuDescription = "Tests Pale_Oil-Fleatopia (pinata reward) and Guardian's_Memento (Seth) in Fleatopia.",
        Revision = 2026123001,
    };

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Aqueduct_05, PrimitiveGateNames.left1);
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Pale_Oil__Fleatopia)!.Wrap().WithVariousItems().WithAllPersistent());
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Guardian_s_Memento)!.Wrap().WithVariousItems().WithAllPersistent());
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Start)!.Wrap()
            .Add(Finder.GetItem(ItemNames.Swift_Step)!)
            .Add(Finder.GetItem(ItemNames.Needolin)!)
            .Add(Finder.GetItem(ItemNames.Cling_Grip)!)
            .Add(Finder.GetItem(ItemNames.Clawline)!)
            .Add(Finder.GetItem(ItemNames.Faydown_Cloak)!));
    }

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        StartAct3();
        PlayerDataAccess.CaravanTroupeLocation = GlobalEnums.CaravanTroupeLocations.Aqueduct;
        PlayerDataAccess.FleaGamesCanStart = true;
        PlayerDataAccess.FleaGamesStarted = true;
        PlayerDataAccess.SethJoinedFleatopia = true;
        PlayerDataAccess.SethNpcLocation = GlobalEnums.SethNpcLocations.Fleatopia;
        PlayerDataAccess.fleaGames_juggling_highscore = 0;
        PlayerDataAccess.fleaGames_bouncing_highscore = 0;
        PlayerDataAccess.fleaGames_dodging_highscore = 0;
        PlayerDataAccess.FleaGamesPinataHit = false;
        PlayerDataAccess.FleaGamesEnded = false;
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Beat Champion Scores", () => SetHighScores(31, 43, 66));
        yield return ("Beat Seth Scores", () => SetHighScores(56, 69, 91));
        yield return ("Trigger Pinata Outro", () =>
        {
            if (SceneManager.GetSceneByName(SceneNames.Aqueduct_05_festival) is { isLoaded: true } s)
                s.FindGameObject("Caravan_States")?.LocateMyFSM("Conditions")?.SendEvent("START FESTIVAL OUTRO");
        });
        yield return ("Grant Vanilla Memento", () => Finder.GetItem(ItemNames.Guardian_s_Memento)!.Give(null, new()));
        yield return ("Refresh Persistent Items", () =>
        {
            foreach (string name in new[] { LocationNames.Pale_Oil__Fleatopia, LocationNames.Guardian_s_Memento })
                if (Profile.GetPlacement(name) is { } p)
                    foreach (Item item in p.Items) item.RefreshObtained();
        });
    }

    private static void SetHighScores(int juggling, int bouncing, int dodging)
    {
        PlayerDataAccess.fleaGames_juggling_highscore = juggling;
        PlayerDataAccess.fleaGames_bouncing_highscore = bouncing;
        PlayerDataAccess.fleaGames_dodging_highscore = dodging;
    }
}
