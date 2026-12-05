using Benchwarp.Data;
using ItemChanger.Locations;
using ItemChanger.Serialization;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Locations;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.Tags;
using ItemChanger.Tags;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseLocationList
{
    public static Location Frayed_Rosary__Bilewater => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Bilewater,
        SceneName = SceneNames.Shadow_02,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.3f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__Blasted_Steps => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Blasted_Steps,
        SceneName = SceneNames.Coral_03,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.DirectDeposit,
        Correction = new(0, -1f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__Deep_Docks => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Deep_Docks,
        SceneName = SceneNames.Bone_East_04b,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.DirectDeposit,
        Correction = new(0, -1f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__Greymoor_Above_Yarnaby => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Greymoor_Above_Yarnaby,
        SceneName = SceneNames.Wisp_03,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Frayed_Rosary__Greymoor_Craw_Lake_Ledge => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Greymoor_Craw_Lake_Ledge,
        SceneName = SceneNames.Greymoor_15,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__Greymoor_West_Craw_Lake => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Greymoor_West_Craw_Lake,
        SceneName = SceneNames.Greymoor_15b,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -0.7f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__High_Halls => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__High_Halls,
        SceneName = SceneNames.Hang_16,
        ObjectName = "laundry_basket (1)/Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -0.9f),
        Tags = [
            new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true },
            new UnsupportedContainerTag { ContainerType = ContainerNames.Chest },  // Weird physics
            SmallFleaPrefabs
        ]
    };

    public static Location Frayed_Rosary__Moss_Grotto_Above_Start => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Moss_Grotto_Above_Start,
        SceneName = SceneNames.Tut_01,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.StraightUp,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Frayed_Rosary__Mosshome => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Mosshome,
        SceneName = SceneNames.Mosstown_02,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__Putrified_Ducts => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Putrified_Ducts,
        SceneName = SceneNames.Aqueduct_01,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Frayed_Rosary__Shellwood => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Shellwood,
        SceneName = SceneNames.Shellwood_01,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.DirectDeposit,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Frayed_Rosary__Sinners_Road => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Sinners_Road,
        SceneName = SceneNames.Dust_01,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__The_Marrow => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__The_Marrow,
        SceneName = SceneNames.Bone_10,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.StraightUp,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__The_Slab_Choral_Entrance => new DualLocation
    { 
        Name = LocationNames.Frayed_Rosary__The_Slab_Choral_Entrance,
        Test = new SDBool(SceneNames.Slab_02, "Collectable Item Pickup"),
        FalseLocation = new DelayedShinyLocation
        {
            Name = LocationNames.Frayed_Rosary__The_Slab_Choral_Entrance,
            ObjectName = "Slab Chain cage_small_break (2)/lamp/Broken/Collectable Item Pickup",
            SceneName = SceneNames.Slab_02,
            FlingType = Enums.FlingType.Everywhere,
            Correction = default,
            GiveEarly = new BoxedBool { Value = true }
        },
        TrueLocation = new CoordinateLocation
        {
            SceneName = SceneNames.Slab_02,
            Name = LocationNames.Frayed_Rosary__The_Slab_Choral_Entrance,
            X = 53.45f,
            Y = 21.21f,
            FlingType = Enums.FlingType.Everywhere,
            ForceDefaultContainer = true,
            Managed = false,
        }
    };

    public static Location Frayed_Rosary__The_Slab_East => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__The_Slab_East,
        SceneName = SceneNames.Slab_18,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__The_Slab_West => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__The_Slab_West,
        SceneName = SceneNames.Slab_22,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.StraightUp,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Frayed_Rosary__Underworks_Choral_Exit => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Underworks_Choral_Exit,
        SceneName = SceneNames.Under_07c,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.DirectDeposit,
        Correction = new(0, -1f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__Underworks_Ventrica => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Underworks_Ventrica,
        SceneName = SceneNames.Under_12,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Frayed_Rosary__Wormways => new ObjectLocation
    {
        Name = LocationNames.Frayed_Rosary__Wormways,
        SceneName = SceneNames.Crawl_02,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.DirectDeposit,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Heavy_Rosary_Necklace__Choral_Chambers => new ObjectLocation
    {
        Name = LocationNames.Heavy_Rosary_Necklace__Choral_Chambers,
        SceneName = SceneNames.Song_04,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Heavy_Rosary_Necklace__Whispering_Vaults => new ObjectLocation
    {
        Name = LocationNames.Heavy_Rosary_Necklace__Whispering_Vaults,
        SceneName = SceneNames.Library_09,
        ObjectName = "Collectable Item Pickup (1)",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Pale_Rosary_Necklace__Far_Fields => new AntStringLocation
    {
        Name = LocationNames.Pale_Rosary_Necklace__Far_Fields,
        SceneName = SceneNames.Bone_East_24,
        ObjectName = "ant_item_string"
    };

    public static Location Pale_Rosary_Necklace__High_Halls_Vault => new DualLocation
    {
        Name = LocationNames.Pale_Rosary_Necklace__High_Halls_Vault,
        SceneName = SceneNames.Hang_06_bank,
        Test = new PDBool(nameof(PlayerData.rosaryThievesInBank)),
        FalseLocation = new ObjectLocation
        {
            Name = LocationNames.Pale_Rosary_Necklace__High_Halls_Vault,
            SceneName = SceneNames.Hang_06_bank,
            ObjectName = "Thief Scene Control/Thieves Not Here/Chest",
            Correction = default,
            Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Chest, Priority = true }]
        },
        TrueLocation = new ObjectLocation
        {
            Name = LocationNames.Pale_Rosary_Necklace__High_Halls_Vault,
            SceneName = SceneNames.Hang_06_bank,
            ObjectName = "Thief Scene Control/Thieves Here/Chest",
            Correction = default,
            Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Chest, Priority = true }]
        }
    };

    public static Location Rosary_Necklace__Choral_Chambers_Gourmand => new ObjectLocation
    {
        Name = LocationNames.Rosary_Necklace__Choral_Chambers_Gourmand,
        SceneName = SceneNames.Song_09,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Rosary_Necklace__Choral_Chambers_Whiteward => new ObjectLocation
    {
        Name = LocationNames.Rosary_Necklace__Choral_Chambers_Whiteward,
        SceneName = SceneNames.Song_07,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Rosary_Necklace__Hunters_March => new AntStringLocation
    {
        Name = LocationNames.Rosary_Necklace__Hunters_March,
        SceneName = SceneNames.Ant_04_left,
        ObjectName = "ant_item_string"
    };

    //public const string Rosary_Necklace__Quest_Pilgrims = "Rosary_Necklace-Quest_Pilgrims"; // Garb of the Pilgrims quest reward

    public static Location Rosary_Necklace__Wisp_Thicket => new DualLocation
    {
        Name = LocationNames.Rosary_Necklace__Wisp_Thicket,
        SceneName = SceneNames.Wisp_02,
        Test = new SDBool(SceneNames.Wisp_02, "Breakable Hang Sack 3 (1)"),
        FalseLocation = new DelayedShinyLocation
        {
            Name = LocationNames.Rosary_Necklace__Wisp_Thicket,
            SceneName = SceneNames.Wisp_02,
            ObjectName = "Collectable Scene/Collectable Item Pickup",
            Correction = default,
            GiveEarly = new BoxedBool { Value = true }
        },
        TrueLocation = new ObjectLocation
        {
            Name = LocationNames.Rosary_Necklace__Wisp_Thicket,
            SceneName = SceneNames.Wisp_02,
            ObjectName = "Collectable Scene/Collectable Item Pickup",
            Correction = default,
            ForceDefaultContainer = true,
            Tags = [new OriginalContainerTag{ ContainerType = ContainerNames.Shiny, Force = true }, new ShinyNoFlingTag()]
        }
    };

    public static Location Rosary_String__Far_Fields_Seamstress => new ObjectLocation
    {
        Name = LocationNames.Rosary_String__Far_Fields_Seamstress,
        SceneName = SceneNames.Bone_East_14,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Rosary_String__Shellwood_Bench => new ObjectLocation
    {
        Name = LocationNames.Rosary_String__Shellwood_Bench,
        SceneName = SceneNames.Shellwood_01b,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.StraightUp,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Rosary_String__Shellwood_Chapel => new ObjectLocation
    {
        Name = LocationNames.Rosary_String__Shellwood_Chapel,
        SceneName = SceneNames.Shellwood_25,
        ObjectName = "Collectable Item Pickup (1)",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };
}
