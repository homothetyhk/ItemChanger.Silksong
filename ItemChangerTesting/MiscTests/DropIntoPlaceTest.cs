using Benchwarp.Data;
using ItemChanger.Containers;
using ItemChanger.Enums;
using ItemChanger.Locations;
using ItemChanger.Silksong.Components;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.RawData;
using UnityEngine;

namespace ItemChangerTesting.MiscTests;

internal class DropIntoPlaceTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.MiscTests,
        MenuName = "DropIntoPlace",
        MenuDescription = "Spawns a chest above Bonetown's floor to verify DropIntoPlace snaps it flush to terrain.",
        Revision = 2026123100,
    };

    public override void Setup(TestArgs args)
    {
        CommonLocations.StartInBonebottom();
        Profile.AddPlacement(MakeChestPlacement(SceneNames.Bonetown, 65f, 12f));
    }

    public override IEnumerable<(string, Action)> TestMethods() =>
    [
        ("Spawn Chest Above Hero", SpawnChestAboveHero),
    ];

    private void SpawnChestAboveHero()
    {
        if (HeroController.instance is not { } hc) return;
        Vector3 pos = hc.transform.position + new Vector3(0f, 4f, 0f);
        var placement = MakeChestPlacement(hc.gameObject.scene.name, pos.x, pos.y);
        ContainerInfo info = ContainerInfo.FromPlacementAndItems(placement, placement.Items, hc.gameObject.scene, ContainerNames.Chest, FlingType.Everywhere);
        GameObject chest = ChestContainer.Instance.GetNewContainer(info);
        chest.GetComponent<DropIntoPlace>().LogResults = true;
        ChestContainer.Instance.ApplyTargetContext(chest, pos, Vector3.zero);
    }

    private ItemChanger.Placements.Placement MakeChestPlacement(string scene, float x, float y) =>
        new CoordinateLocation { Name = "DropIntoPlace Chest", SceneName = scene, X = x, Y = y, FlingType = FlingType.Everywhere, Managed = false, ForceDefaultContainer = false }
            .Wrap()
            .Add(Finder.GetItem(ItemNames.Surgeon_s_Key)!)
            .Add(Finder.GetItem(ItemNames.Everbloom)!);
}
