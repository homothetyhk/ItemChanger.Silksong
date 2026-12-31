using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class TrobbioDeskLocationTest : Test
{
    // quests.json lacks the real internal name for Pain, Anguish and Misery.
    private const string TormentedTrobbioQuestName = "Tormented Trobbio";

    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Trobbio Desk (Quill + Notes)",
        MenuDescription = "Tests the Act 2/3 quill and lore tablet locations on Trobbio's desk in Library_13b.",
        Revision = 2026123001,
    };

    public override void Setup(TestArgs args)
    {
        StartAt(new CoordinateStartDef()
        {
            SceneName = SceneNames.Library_13b,
            X = 22.0f,
            Y = 5.6f,
            MapZone = GlobalEnums.MapZone.NONE,
        });

        Profile.AddPlacement(Finder.GetLocation(LocationNames.Quill__Red)!.Wrap()
            .Add(Finder.GetItem(ItemNames.Surgeon_s_Key)!)
            .Add(Finder.GetItem(ItemNames.Flea)!));
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Quill__Purple)!.Wrap()
            .Add(Finder.GetItem(ItemNames.Mask_Shard)!)
            .Add(Finder.GetItem(ItemNames.Flea)!));
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Lore_Tablet__Trobbio_Notes)!.Wrap()
            .Add(Finder.GetItem(ItemNames.Spool_Fragment)!));
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Lore_Tablet__Tormented_Trobbio_Notes)!.Wrap()
            .Add(Finder.GetItem(ItemNames.Spool_Fragment)!));
    }

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        // Pre-own White Quill to confirm desk quills ignore and preserve hasQuill/QuillState.
        PlayerDataAccess.hasQuill = true;
        PlayerDataAccess.QuillState = 1;
        PlayerDataAccess.blackThreadWorld = false;
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Switch To Act 2", () => { PlayerDataAccess.blackThreadWorld = false; ReloadLibrary13b(); });
        yield return ("Switch To Act 3 (Quest Accepted)", () => { StartAct3(); QuestUtil.SetAccepted(TormentedTrobbioQuestName); ReloadLibrary13b(); });
        yield return ("Switch To Act 3 (Quest Not Accepted)", () => { StartAct3(); ClearQuest(TormentedTrobbioQuestName); ReloadLibrary13b(); });
    }

    private static void ClearQuest(string questName)
    {
        if (QuestManager.TryGetFullQuestBase(questName, out FullQuestBase quest))
        {
            quest.Completion = default;
        }
    }

    private static void ReloadLibrary13b() => GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo()
    {
        SceneName = SceneNames.Library_13b,
        EntryGateName = PrimitiveGateNames.left1,
        Visualization = GameManager.SceneLoadVisualizations.Default,
    });
}
