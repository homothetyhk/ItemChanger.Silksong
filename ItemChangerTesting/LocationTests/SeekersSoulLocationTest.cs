using Benchwarp.Data;
using ItemChanger.Silksong.RawData;

namespace ItemChangerTesting.LocationTests;

internal class SeekersSoulLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Seeker's Soul Location",
        MenuDescription = "Test items at the Seeker's Soul Location.",
        Revision = 2026120900
    };

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Shadow_Bilehaven_Room, PrimitiveGateNames.left1);
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Seeker_s_Soul)!.Wrap().Add(Finder.GetItem(ItemNames.Surgeon_s_Key)!));
    }
}
