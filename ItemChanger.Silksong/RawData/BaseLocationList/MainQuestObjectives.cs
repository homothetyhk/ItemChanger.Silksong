using Benchwarp.Data;
using ItemChanger.Locations;
using ItemChanger.Serialization;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Locations;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.Tags;
using ItemChanger.Silksong.Tags.SpecialLocationTags;
using ItemChanger.Tags;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseLocationList
{
    private static IEnumerable<Tag> HeartTags(string sceneName, string objectName, string deepMemoryZoneEffect = "")
    {
        yield return new DeactivateObjectTag
        {
            SceneName = sceneName,
            ObjectName = $"{objectName}/Item Display Folder/Heartbeat Audio"
        };
        yield return new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Priority = true };
        if (deepMemoryZoneEffect != "")
            yield return new PlacementItemsDeepMemoryHintBoxTag
            {
                SceneName = sceneName,
                DeepMemoryObjectName = deepMemoryZoneEffect
            };
        yield return new ShinyControlTag { Info = new() { RemoveShinyEventFlags = ShinyContainer.RemoveShinyEventFlags.OnPickup } };  // Suppress Heart Msg
    }

    private static ObjectLocation CreateHeartLocation(string name, string sceneName, string objectName, string deepMemoryZoneEffect = "") => new()
    {
        Name = name,
        SceneName = sceneName,
        ObjectName = objectName,
        Correction = new(0, -1.5f),
        Tags = [.. HeartTags(sceneName, objectName, deepMemoryZoneEffect)]
    };

    public static Location Conjoined_Heart => CreateHeartLocation(
        name: LocationNames.Conjoined_Heart,
        sceneName: SceneNames.Clover_01,
        objectName: "Memory Scene Control/Memory Scene After/Collectable Item Pickup",
        deepMemoryZoneEffect: "Memory Scene Control/Memory Scene/Deep memory zone effect");

    public static Location Encrusted_Heart => new DualLocation
    {
        Name = LocationNames.Encrusted_Heart,
        SceneName = SceneNames.Coral_Tower_01,
        Test = new PDBool(nameof(PlayerData.coralKingHeartAppeared)),
        FalseLocation = new DelayedShinyLocation
        {
            Name = LocationNames.Encrusted_Heart,
            SceneName = SceneNames.Coral_Tower_01,
            ObjectName = "Memory Group/after/GK_collapse/Collectable Item Pickup Heart",
            Correction = default,
            GiveEarly = new BoxedBool { Value = true },
            Tags = [
                .. HeartTags(SceneNames.Coral_Tower_01, "Memory Group/after/GK_collapse/Collectable Item Pickup Heart", "Memory Group/before/Deep memory zone effect"),
                new EncrustedHeartLocationTag()
            ]
        },
        TrueLocation = CreateHeartLocation(
            name: LocationNames.Encrusted_Heart,
            sceneName: SceneNames.Coral_Tower_01,
            objectName: "Memory Group/after/Collectable Item Pickup Heart").WithTag(new ShinyNoFlingTag())
    };

    public static Location Hunter_s_Heart => CreateHeartLocation(
        name: LocationNames.Hunter_s_Heart,
        sceneName: SceneNames.Ant_Queen,
        objectName: "Memory Group/gone/Collectable Item Pickup",
        deepMemoryZoneEffect: "Memory Group/here/Deep memory zone effect");

    public static Location Pollen_Heart => CreateHeartLocation(
        name: LocationNames.Pollen_Heart,
        sceneName: SceneNames.Shellwood_11b,
        objectName: "memory_font/Completed/Collectable Item Pickup",
        deepMemoryZoneEffect: "memory_font/Uncompleted/Memory Group/Deep memory zone effect")
        .WithTag(new DeactivateObjectTag
        {
            SceneName = SceneNames.Shellwood_11b,
            ObjectName = "memory_font/Completed/Collectable Item Pickup/Item Display Folder/Pt Pollen"
        })
        .WithTag(new DeactivateIfItemIsMissingTag
        {
            SceneName = SceneNames.Shellwood_11b,
            ObjectName = "memory_font/Completed/Collectable Item Pickup/Item Display Folder/shellwood_font_flower_bud (2)",
            ItemName = ItemNames.Pollen_Heart
        });
}
