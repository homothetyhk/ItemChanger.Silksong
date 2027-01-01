using Benchwarp.Data;
using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;

namespace ItemChangerTesting.LocationTests;

internal class SilkHeartUnravelledLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Silk Heart - Unravelled Location Test",
        MenuDescription = "Test items at the Unravelled Silk Heart location.",
        Revision = 2026120700
    };

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        BaseItemList.Surgeon_s_Key.GiveImmediate(new());
    }

    public override void Setup(TestArgs args)
    {
        StartAt(new CoordinateStartDef { SceneName = SceneNames.Ward_02, X = 38, Y = 62.5f, RespawnFacingRight = true });
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Silk_Heart__Unravelled)!.Wrap().Add(RosariesItem.MakeRosariesItem(123)));
    }
}
