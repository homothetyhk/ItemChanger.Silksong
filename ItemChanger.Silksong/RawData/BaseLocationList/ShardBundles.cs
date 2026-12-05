using Benchwarp.Data;
using ItemChanger.Locations;
using ItemChanger.Serialization;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Locations;
using ItemChanger.Silksong.Locations.MultiLocationEnums;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.Tags;
using ItemChanger.Silksong.Tags.SpecialLocationTags;
using ItemChanger.Tags;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseLocationList
{
    public static Location Beast_Shard__Blasted_Steps_Statue => new DualLocation
    {
        Name = LocationNames.Beast_Shard__Blasted_Steps_Statue,
        SceneName = SceneNames.Coral_36,
        Test = new IntComparisonBool
        {
            ToCompare = new SDInt(SceneNames.Coral_36, "Shell Shard Fossil Beast", 4),
            Operator = Enums.ComparisonOperator.Eq,
            Amount = 0
        },
        FalseLocation = new DelayedShinyLocation
        {
            Name = LocationNames.Beast_Shard__Blasted_Steps_Statue,
            SceneName = SceneNames.Coral_36,
            ObjectName = "Shell Shard Collectable Item Pickup Instant",
            Correction = default,
            GiveEarly = new BoxedBool { Value = true },
            Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true}]
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Beast_Shard__Blasted_Steps_Statue,
            SceneName = SceneNames.Coral_36,
            X = 22,
            Y = 48.5f,
            Managed = false,
            ForceDefaultContainer = true
        }
    };

    public static Location Beast_Shard__Craggler => new DualLocation
    {
        Name = LocationNames.Beast_Shard__Craggler,
        SceneName = SceneNames.Crawl_04,
        Test = new PDBool(nameof(PlayerData.roofCrabDefeated)),
        FalseLocation = new DelayedShinyLocation
        {
            Name = LocationNames.Beast_Shard__Craggler,
            SceneName = SceneNames.Crawl_04,
            ObjectName = "Roof Crab/Corpse Roof Crab(Clone)/Chunks/Collectable Item Pickup Instant",
            Correction = default,
            GiveEarly = new Negation { Bool = new PDBool(nameof(PlayerData.roofCrabDefeated)) },
            WaitFrames = 3  // Wait for corpse spawn
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Beast_Shard__Craggler,
            SceneName = SceneNames.Crawl_04,
            X = 87.5f,
            Y = 10.5f,
            Managed = false,
            ForceDefaultContainer = true
        }
    };

    public static Location Beast_Shard__Deep_Docks_Diving_Bell => new ObjectLocation
    {
        Name = LocationNames.Beast_Shard__Deep_Docks_Diving_Bell,
        SceneName = SceneNames.Dock_11,
        ObjectName = "Collectable Item Pickup",
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny }]
    };
    
    public static Location Beast_Shard__Marrowmaw => new DualLocation
    {
        Name = LocationNames.Beast_Shard__Marrowmaw,
        SceneName = SceneNames.Tut_01,
        Test = new Disjunction(new PDBool(nameof(PlayerData.blackThreadWorld)), new SDBool(SceneNames.Tut_01, "Bone Thumper")),
        FalseLocation = new EnemyItemDropLocation
        {
            Name = LocationNames.Beast_Shard__Marrowmaw,
            SceneName = SceneNames.Tut_01,
            EnemyObjectName = "Black Thread States Thread Only Variant/Normal World/Bone Thumper"
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Beast_Shard__Marrowmaw,
            SceneName = SceneNames.Tut_01,
            X = 100.5f,
            Y = 17.5f,
            Managed = false,
            ForceDefaultContainer = true
        }
    };

    // Moorwing should only be logically accessible in Greymoor_05, their alt location.
    // For convenience, IC also makes the item drop available in Greymoor_08 if encountered early.
    public static Location Beast_Shard__Moorwing => new MultiLocation<MoorwingState>
    {
        Name = LocationNames.Beast_Shard__Moorwing,
        Selector = EnumValueProviders.MoorwingStateProvider,
        Locations = new Dictionary<MoorwingState, Location>
        {
            [MoorwingState.Alive] = new MoorwingLocation { Name = LocationNames.Beast_Shard__Moorwing },
            [MoorwingState.DeadInGreymoor05] = new CoordinateLocation
            {
                Name = LocationNames.Beast_Shard__Moorwing,
                SceneName = SceneNames.Greymoor_05,
                X = 51,
                Y = 6.5f,
                Managed = false,
                ForceDefaultContainer = true
            },
            [MoorwingState.DeadInGreymoor08Land] = new CoordinateLocation
            {
                Name = LocationNames.Beast_Shard__Moorwing,
                SceneName = SceneNames.Greymoor_08,
                X = 33.5f,
                Y = 5.5f,
                Managed = false,
                ForceDefaultContainer = true
            },
            [MoorwingState.DeadInGreymoor08Water] = new CoordinateLocation
            {
                Name = LocationNames.Beast_Shard__Moorwing,
                SceneName = SceneNames.Greymoor_08,
                X = 106.5f,
                Y = 5.5f,
                Managed = false,
                ForceDefaultContainer = true
            },
        }
    };

    public static Location Beast_Shard__Rhinogrund_Memorium => new DualLocation
    {
        Name = LocationNames.Beast_Shard__Rhinogrund_Memorium,
        SceneName = SceneNames.Arborium_02,
        Test = new SDBool(SceneNames.Arborium_02, "Rhino"),
        FalseLocation = new EnemyItemDropLocation
        {
            Name = LocationNames.Beast_Shard__Rhinogrund_Memorium,
            SceneName = SceneNames.Arborium_02,
            EnemyObjectName = "Rhino Scene/Rhino"
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Beast_Shard__Rhinogrund_Memorium,
            SceneName = SceneNames.Arborium_02,
            X = 106,
            Y = 9.5f,
            Managed = false,
            ForceDefaultContainer = true
        }
    };

    public static Location Beast_Shard__Rhinogrund_Pilgrims_Rest => new DualLocation
    {
        Name = LocationNames.Beast_Shard__Rhinogrund_Pilgrims_Rest,
        SceneName = SceneNames.Bone_East_10_Church,
        Test = new Disjunction(new PDBool(nameof(PlayerData.blackThreadWorld)), new PDBool(nameof(PlayerData.churchRhinoKilled))),
        FalseLocation = new RhinogrundPilgrimsRestLocation
        {
            Name = LocationNames.Beast_Shard__Rhinogrund_Pilgrims_Rest,
            SceneName = SceneNames.Bone_East_10_Church,
            EnemyObjectName = "Rhino Scene/Rhino",
            Tags = [new KeepPilgrimsRestRhinoCagedTag()]
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Beast_Shard__Rhinogrund_Pilgrims_Rest,
            SceneName = SceneNames.Bone_East_10_Church,
            X = 139.5f,
            Y = 11.5f,
            Managed = false,
            ForceDefaultContainer = true,
            Tags = [new KeepPilgrimsRestRhinoCagedTag()]
        }
    };

    public static Location Shard_Bundle__Cogwork_Core => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Cogwork_Core,
        SceneName = SceneNames.Cog_10,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -0.2f),
        Tags = [
            new OriginalContainerTag { ContainerType = ContainerNames.Shiny, LowPriority = true },
            new AdjustPositiionIfUnexpectedContainerTag  // Desk overlaps chest lid when opened.
            {
                SceneName = SceneNames.Cog_10,
                ObjectName = "dock_b__0049_table_wide",
                Adjustment = new(0, 0, 0.01f),
                ExpectedContainerType = ContainerNames.Shiny
            },
            new AdjustPositiionIfUnexpectedContainerTag
            {
                SceneName = SceneNames.Cog_10,
                ObjectName = "dock_b__0049_table_wide (1)",
                Adjustment = new(0, 0, 0.01f),
                ExpectedContainerType = ContainerNames.Shiny
            }
        ]
    };

    public static Location Shard_Bundle__Deep_Docks_Forge => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Deep_Docks_Forge,
        SceneName = SceneNames.Room_Forge,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1),
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Shard_Bundle__Deep_Docks_South => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Deep_Docks_South,
        SceneName = SceneNames.Dock_02,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.StraightUp,
        Correction = new(0, -1),
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Shard_Bundle__Greymoor_Lower => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Greymoor_Lower,
        SceneName = SceneNames.Greymoor_05,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = default,
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Shard_Bundle__Greymoor_Upper => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Greymoor_Upper,
        SceneName = SceneNames.Greymoor_12,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.3f),
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Shard_Bundle__Memorium => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Memorium,
        SceneName = SceneNames.Arborium_11,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Shard_Bundle__Sinners_Road => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Sinners_Road,
        SceneName = SceneNames.Dust_06,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.DirectDeposit,
        Correction = default,
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny }, SmallFleaPrefabs]
    };

    public static Location Shard_Bundle__Shellwood => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Shellwood,
        SceneName = SceneNames.Shellwood_13,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.StraightUp,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }]
    };

    public static Location Shard_Bundle__The_Cauldron => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__The_Cauldron,
        SceneName = SceneNames.Under_18,
        ObjectName = "Collectable Item Pickup (1)",
        FlingType = Enums.FlingType.StraightUp,
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Shard_Bundle__The_Slab => new SlabShardBundleLocation
    {
        Name = LocationNames.Shard_Bundle__The_Slab,
        ObjectName = "Slab Chain cage_small_break/lamp/Broken/Collectable Item Pickup",
        SceneName = SceneNames.Slab_04,
        FlingType = Enums.FlingType.Everywhere,
        ForceDefaultContainer = true,
        Correction = default,
        GiveEarly = new Negation { Bool = new SlabShardBundleLocation.IsCageBrokenBool { LocationName = LocationNames.Shard_Bundle__The_Slab } }
    };

    public static Location Shard_Bundle__Underworks_Exhaust => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Underworks_Exhaust,
        SceneName = SceneNames.Library_12,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = new(0, -1.4f),
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, LowPriority = true }, SmallFleaPrefabs]
    };

    public static Location Shard_Bundle__Underworks_West => new ObjectLocation
    {
        Name = LocationNames.Shard_Bundle__Underworks_West,
        SceneName = SceneNames.Under_03,
        ObjectName = "Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = default,
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny }]
    };
}
