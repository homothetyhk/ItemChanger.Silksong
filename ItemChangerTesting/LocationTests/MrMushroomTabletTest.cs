using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;

namespace ItemChangerTesting.LocationTests;

internal class MrMushroomTabletTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Mr Mushroom tablet",
        MenuDescription = "Tests the Mr Mushroom riddle tablet location in Putrified Ducts.",
        Revision = 2026123000,
    };

    public override void Setup(TestArgs args)
    {
        StartAt(new CoordinateStartDef() { SceneName = SceneNames.Aqueduct_05, X = 240.0f, Y = 82.58f, MapZone = GlobalEnums.MapZone.NONE });
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Lore_Tablet__Mr_Mushroom)!.Wrap().WithVariousItems().WithAllPersistent());
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Start)!.Wrap()
            .Add(Finder.GetItem(ItemNames.Swift_Step)!)
            .Add(Finder.GetItem(ItemNames.Cling_Grip)!)
            .Add(Finder.GetItem(ItemNames.Clawline)!)
            .Add(Finder.GetItem(ItemNames.Faydown_Cloak)!)
            .Add(Finder.GetItem(ItemNames.Silk_Soar)!));
    }

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        StartAct3();
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Grant Mr Mushroom Lore", () => Finder.GetItem(ItemNames.Lore_Tablet__Mr_Mushroom)!.Give(null, new()));
        yield return ("Accept Passing of the Age", () => QuestUtil.SetAccepted(Quests.Mr_Mushroom));
        yield return ("Complete Passing of the Age", () => QuestUtil.SetCompleted(Quests.Mr_Mushroom));
    }
}
