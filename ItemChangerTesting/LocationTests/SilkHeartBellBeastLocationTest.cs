using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class SilkHeartBellBeastLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Bell Beast Silk Heart Location",
        MenuDescription = "Test items at the Bell Beast Silk Heart location.",
        Revision = 2026120600,
    };

    protected override void OnEnterGame()
    {
        base.OnEnterGame();

        PlayerDataAccess.hasNeedleThrow = true;
        ToolItemManager.AutoEquip(ToolItemManager.GetToolByName("Silk Spear"));
        PlayerDataAccess.silk = 9;
    }

    public override void Setup(TestArgs args)
    {
        StartAt(new CoordinateStartDef { SceneName = SceneNames.Bone_05, X = 85.5f, Y = 4.5f, RespawnFacingRight = true });
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Silk_Heart__Bell_Beast)!.Wrap().Add(Finder.GetItem(ItemNames.Surgeon_s_Key)!));
    }
}
