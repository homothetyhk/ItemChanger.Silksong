using ItemChanger;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Tags;

namespace ItemChangerTesting.ItemTests;

internal class SilkHeartItemTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.ItemTests,
        MenuName = "Silk Heart Items",
        MenuDescription = "Test various placements of Silk Heart items.",
        Revision = 2026120700
    };

    public override void Setup(TestArgs args)
    {
        CommonLocations.StartInBonebottom();

        int i = 0;

        // Normal heart.
        Profile.AddPlacement(CommonLocations.GetBonebottomLocation(i++).Wrap().Add(Finder.GetItem(ItemNames.Silk_Heart)!));
        // Heart containing rosaries.
        Profile.AddPlacement(CommonLocations.GetBonebottomLocation(i++).Wrap().Add(Finder.GetItem(ItemNames.Silk_Heart)!).Add(RosariesItem.MakeRosariesItem(123)));
        // Heart forced into shiny.
        Profile.AddPlacement(
            CommonLocations.GetBonebottomLocation(i++)
                .WithTag(new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }).Wrap()
                .Add(Finder.GetItem(ItemNames.Silk_Heart)!));
        // Heart in chest.
        Profile.AddPlacement(
            CommonLocations.GetBonebottomLocation(i++)
                .WithTag(new OriginalContainerTag { ContainerType = ContainerNames.Chest, Force = true }).Wrap()
                .Add(Finder.GetItem(ItemNames.Silk_Heart)!).Add(RosariesItem.MakeRosariesItem(123)));
    }
}
