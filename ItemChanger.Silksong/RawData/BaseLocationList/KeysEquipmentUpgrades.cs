using Benchwarp.Data;
using ItemChanger.Locations;
using ItemChanger.Serialization;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Locations;
using ItemChanger.Silksong.Modules;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.Tags;
using ItemChanger.Tags;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseLocationList
{
    public static Location Craftmetal__Blasted_Steps => new DelayedShinyLocation
    {
        Name = LocationNames.Craftmetal__Blasted_Steps,
        SceneName = SceneNames.Coral_32,
        ObjectName = "tool_metal_deposit/Collectable Item Pickup - Tool Metal",
        FlingType = Enums.FlingType.Everywhere,
        GiveEarly = new Negation { Bool = new SDBool(SceneNames.Coral_32, "tool_metal_deposit") },
        Correction = default,
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
    };

    public static Location Craftmetal__Deep_Docks => new ObjectLocation
    {
        Name = LocationNames.Craftmetal__Deep_Docks,
        SceneName = SceneNames.Dock_03,
        ObjectName = "City Shard Chest",
        Correction = default,
    }.WithTag(new OriginalContainerTag
    {
        ContainerType = ContainerNames.Chest,
        Priority = true,
    });

    public static Location Craftmetal__Putrified_Ducts => new DelayedShinyLocation
    {
        Name = LocationNames.Craftmetal__Putrified_Ducts,
        SceneName = SceneNames.Aqueduct_05,
        ObjectName = "tool_metal_deposit/Collectable Item Pickup - Tool Metal",
        FlingType = Enums.FlingType.Everywhere,
        GiveEarly = new Negation { Bool = new SDBool(SceneNames.Aqueduct_05, "tool_metal_deposit") },
        Correction = default,
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
    };

    public static Location Craftmetal__The_Marrow => new DelayedShinyLocation
    {
        Name = LocationNames.Craftmetal__The_Marrow,
        SceneName = SceneNames.Bone_07,
        ObjectName = "Explode Sequence/tool_metal_deposit/Collectable Item Pickup - Tool Metal",
        FlingType = Enums.FlingType.Everywhere,
        GiveEarly = new Negation { Bool = new SDBool(SceneNames.Bone_07, "tool_metal_deposit") },
        Correction = default,
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
    };

    public static Location Craftmetal__Underworks => new DelayedShinyLocation
    {
        Name = LocationNames.Craftmetal__Underworks,
        SceneName = SceneNames.Under_19b,
        ObjectName = "tool_metal_deposit/Collectable Item Pickup - Tool Metal",
        FlingType = Enums.FlingType.Everywhere,
        GiveEarly = new Negation { Bool = new SDBool(SceneNames.Under_19b, "tool_metal_deposit") },
        Correction = default,
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
    };

    public static Location Craftmetal__Wisp_Thicket => new DelayedShinyLocation
    {
        Name = LocationNames.Craftmetal__Wisp_Thicket,
        SceneName = SceneNames.Wisp_05,
        ObjectName = "sc_cart_plat/Art/tool_metal_deposit/Collectable Item Pickup - Tool Metal",
        FlingType = Enums.FlingType.Everywhere,
        GiveEarly = new Negation { Bool = new SDBool(SceneNames.Wisp_05, "tool_metal_deposit") },
        Correction = default,
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
    };

    public static Location Hunter_s_Journal => new DualLocation()
    {
        SceneName = SceneNames.Halfway_01,
        Name = LocationNames.Hunter_s_Journal,
        Test = new PDBool(nameof(PlayerData.nuuMementoAwarded)),
        TrueLocation = new CoordinateLocation()
        {
            SceneName = SceneNames.Halfway_01,
            Name = LocationNames.Hunter_s_Journal,
            X = 29f,
            Y = 20.57f,
            Managed = false,
            ForceDefaultContainer = true,
        },
        FalseLocation = new NuuJournalLocation()
        {
            SceneName = SceneNames.Halfway_01,
            Name = LocationNames.Hunter_s_Journal,
            Tags = [
                new RequiredModuleTag<NuuIsHomeOverride>()
                ]
        },
    };

    public static Location Tool_Pouch__Nuu => new DualLocation()
    {
        SceneName = SceneNames.Halfway_01,
        Name = LocationNames.Tool_Pouch__Nuu,
        Test = new PDBool(nameof(PlayerData.nuuMementoAwarded)),
        TrueLocation = new CoordinateLocation()
        {
            SceneName = SceneNames.Halfway_01,
            Name = LocationNames.Tool_Pouch__Nuu,
            X = 27f,
            Y = 20.57f,
            Managed = false,
            ForceDefaultContainer = true,
        },
        FalseLocation = new NuuToolPouchLocation()
        {
            RequiredBossKills = 10,
            SceneName = SceneNames.Halfway_01,
            Name = LocationNames.Tool_Pouch__Nuu,
            Tags = [
                new RequiredModuleTag<NuuIsHomeOverride>(),
                ]
        }
    };
}