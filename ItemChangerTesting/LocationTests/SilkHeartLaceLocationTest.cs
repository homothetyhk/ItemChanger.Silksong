using Benchwarp.Data;
using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;

namespace ItemChangerTesting.LocationTests;

internal class SilkHeartLaceLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Silk Heart - Lace Location Test",
        MenuDescription = "Test placing items at the Lace 2 Silk Heart location.",
        Revision = 2026120700,
    };

    public override void Setup(TestArgs args)
    {
        StartAt(new CoordinateStartDef { SceneName = SceneNames.Song_Tower_01, X = 49.27f, Y = 101f, RespawnFacingRight = true });
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Silk_Heart__Lace)!.Wrap().Add(Finder.GetItem(ItemNames.Surgeon_s_Key)!));
    }
}
