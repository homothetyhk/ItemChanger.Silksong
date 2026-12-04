using ItemChanger;
using ItemChanger.Silksong.RawData;

namespace ItemChangerTesting.ItemTests;

internal class HeartsTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.ItemTests,
        MenuName = "Heart Items",
        MenuDescription = "Test the Act 3 heart items",
        Revision = 2026120500
    };

    public override void Setup(TestArgs args)
    {
        CommonLocations.StartInBonebottom();

        List<string> items = [ItemNames.Conjoined_Heart, ItemNames.Encrusted_Heart, ItemNames.Hunter_s_Heart, ItemNames.Pollen_Heart];
        for (int i = 0; i < items.Count; i++)
            Profile.AddPlacement(CommonLocations.GetBonebottomLocation(i).Wrap().Add(Finder.GetItem(items[i])!));
    }
}
