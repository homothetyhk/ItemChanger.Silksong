using Benchwarp.Data;
using ItemChanger.Enums;
using ItemChanger.Locations;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Locations;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.Tags;
using ItemChanger.Silksong.Tags.SpecialLocationTags;
using ItemChanger.Tags;
using Silksong.FsmUtil;
using PrepatcherPlugin;
using ItemChanger.Silksong.Locations.MultiLocationEnums;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseLocationList
{
    private static Location CreateWeaverCorpseLocation(
        string name,
        string sceneName,
        string logicObjectName = "Shrine Weaver Ability",
        string spriteObjectPath = "Ability Scene/Burst Deactivate"
    )
    {
        return new ObjectLocation()
        {
            Name = name,
            SceneName = sceneName,
            ObjectName = logicObjectName,
            Correction = default,
            Tags =
            [
                new OriginalContainerTag() { ContainerType = ContainerNames.WeaverCorpse },
                new DestroyOnContainerReplaceTag() { ObjectPath = spriteObjectPath },
            ]
        };
    }

    public static Location Crest_of_Wanderer => new CrestCorpseLocation
    {
        SceneName = SceneNames.Chapel_Wanderer,
        Name = LocationNames.Crest_of_Wanderer,
    };

    public static Location Crest_of_Reaper => new CrestCorpseLocation
    {
        SceneName = SceneNames.Greymoor_20c,
        Name = LocationNames.Crest_of_Reaper,
    };

    public static Location Crest_of_Beast => new CrestCorpseLocation
    {
        SceneName = SceneNames.Ant_19,
        Name = LocationNames.Crest_of_Beast,
    };

    public static Location Crest_of_Architect => new CrestCorpseLocation
    {
        SceneName = SceneNames.Under_20,
        Name = LocationNames.Crest_of_Architect,
    };

    public static Location Crest_of_Shaman => new CrestCorpseLocation
    {
        SceneName = SceneNames.Tut_05,
        Name = LocationNames.Crest_of_Shaman,
    };

    public static Location Crest_of_Witch => new YarnabyLocation
    {
        SceneName = SceneNames.Belltown_Room_doctor,
        Name = LocationNames.Crest_of_Witch,
    };

    public static Location Drifter_s_Cloak => new DualLocation
    {
        SceneName = SceneNames.Bone_East_Umbrella,
        Name = LocationNames.Drifter_s_Cloak,
        Test = new QuestCompletionBool(Quests.Brolly_Get),
        FalseLocation = new DriftersCloakLocation(),
        TrueLocation = new CoordinateLocation()
        {
            SceneName = SceneNames.Bone_East_Umbrella,
            Name = LocationNames.Drifter_s_Cloak,
            X = 23.75f,
            Y = 8f,
            FlingType = Enums.FlingType.Everywhere,
            Managed = false,
        },
    };
    
    public static Location Crest_of_Cursed_Witch => new DualLocation
    {
        SceneName = SceneNames.Room_Witch,
        Name = LocationNames.Crest_of_Cursed_Witch,
        Test = new QuestCompletionBool(Quests.Wood_Witch_Curse),
        FalseLocation = new GreyrootCrestLocation
        {
            SceneName = SceneNames.Room_Witch,
            Name = LocationNames.Crest_of_Cursed_Witch,
            FlingType = FlingType.DirectDeposit,
        },
        TrueLocation = new CoordinateLocation
        {
            SceneName = SceneNames.Room_Witch,
            Name = LocationNames.Crest_of_Cursed_Witch,
            X = 19.7f,
            Y = 6.57f,
            Managed = false,
            FlingType = FlingType.DirectDeposit,
            ForceDefaultContainer = true,
        }.WithTag(new ChangeSceneTag { TargetScene = SceneNames.Shellwood_25b, TargetGate = PrimitiveGateNames.door_curseSequenceEnd }),
    };

    public static Location Eva => new EvaLocation
    {
        SceneName = SceneNames.Weave_10,
        Name = LocationNames.Eva,
    };
    
    public static Location Needle_Strike => new NeedleStrikeLocation
    {
        SceneName = SceneNames.Room_Pinstress,
        Name = LocationNames.Needle_Strike,
    };

    public static Location Faydown_Cloak => new FayfornLocation
    {
        SceneName = SceneNames.Peak_08b,
        Name = LocationNames.Faydown_Cloak,
    };

    public static Location Cross_Stitch => new DualLocation
    {
        SceneName = SceneNames.Organ_01,
        Name = LocationNames.Cross_Stitch,
        FlingType = Enums.FlingType.Everywhere,
        Test = new PDBool(nameof(PlayerData.defeatedPhantom)),
        FalseLocation = new PhantomLocation
        {
            SceneName = SceneNames.Organ_01,
            Name = LocationNames.Cross_Stitch,
            FlingType = Enums.FlingType.Everywhere,
        },
        TrueLocation = new CoordinateLocation
        {
            SceneName = SceneNames.Organ_01,
            Name = LocationNames.Cross_Stitch,
            X = 84.3f,
            Y = 104.6f,
            Managed = false,
            FlingType = Enums.FlingType.Everywhere,
        },
    };

    public static Location Pale_Nails => new PaleNailsLocation
    {
        SceneName = SceneNames.Cradle_03_Destroyed,
        Name = LocationNames.Pale_Nails
    };

    public static Location Rune_Rage => new RuneRageLocation
    {
        SceneName = SceneNames.Slab_10b,
        Name = LocationNames.Rune_Rage,
        FlingType = FlingType.DirectDeposit,
        SpawnPos = new(39, 10)
    };

    public static Location Silk_Heart__Bell_Beast => new DualLocation
    {
        Name = LocationNames.Silk_Heart__Bell_Beast,
        Test = new PDBool(nameof(PlayerData.defeatedBellBeast)),
        FalseLocation = new SilkHeartBellBeastLocation
        {
            Name = LocationNames.Silk_Heart__Bell_Beast,
            SceneName = SceneNames.Bone_05_boss,
            ObjectName = "Silk Heart",
            Correction = default,
            Tags =
            [
                new OriginalContainerTag { ContainerType = ContainerNames.SilkHeart, Force = true },
                new SilkHeartControlTag { Info = new() { WarpSceneName = SceneNames.Bone_05, PlayerDataBoolName = nameof(PlayerData.defeatedBellBeast) } }
            ]
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Silk_Heart__Bell_Beast,
            SceneName = SceneNames.Bone_05,
            X = 90f,
            Y = 5f,
            Managed = false,
            ForceDefaultContainer = true,
            Tags = [new SilkHeartMemoryReturnTag { SceneName = SceneNames.Bone_05, SilkHeartObjectName = "Silk Heart" }]
        }
    };

    private static CoordinateLocation SilkHeartLaceRenewableLocation(string sceneName) => new()
    {
        Name = LocationNames.Silk_Heart__Lace,
        SceneName = sceneName,
        X = 52.5f,
        Y = 101f,
        Managed = false,
        ForceDefaultContainer = true
    };

    public static Location Silk_Heart__Lace => new MultiLocation<LaceTowerState>
    {
        Name = LocationNames.Silk_Heart__Lace,
        SceneName = SceneNames.Song_Tower_01,
        Selector = EnumValueProviders.LaceTowerStateProvider,
        Locations = new Dictionary<LaceTowerState, Location>
        {
            [LaceTowerState.Undefeated] = new ObjectLocation
            {
                Name = LocationNames.Silk_Heart__Lace,
                SceneName = SceneNames.Song_Tower_01,
                ObjectName = "Boss Scene/Silk Heart",
                Correction = default,
                Tags =
                [
                    new OriginalContainerTag { ContainerType = ContainerNames.SilkHeart, Force = true },
                    new SilkHeartControlTag { Info = new() { WarpSceneName = SceneNames.Song_Tower_01, PlayerDataBoolName = nameof(PlayerData.defeatedLaceTower) } }
                ],
            },
            [LaceTowerState.Defeated] = SilkHeartLaceRenewableLocation(SceneNames.Song_Tower_01)
                .WithTag(new SilkHeartMemoryReturnTag { SceneName = SceneNames.Song_Tower_01, SilkHeartObjectName = "Boss Scene/Silk Heart" }),
            [LaceTowerState.DefeatedAct3] = SilkHeartLaceRenewableLocation(SceneNames.Song_Tower_Destroyed)
        }
    };

    public static Location Silk_Heart__Unravelled => new DualLocation
    {
        Name = LocationNames.Silk_Heart__Unravelled,
        Test = new PDBool(nameof(PlayerData.wardBossDefeated)),
        FalseLocation = new ObjectLocation
        {
            Name = LocationNames.Silk_Heart__Unravelled,
            SceneName = SceneNames.Ward_02,
            ObjectName = "Boss Scene Parent/Silk Heart",
            Correction = default,
            Tags =
            [
                new OriginalContainerTag { ContainerType = ContainerNames.SilkHeart, Force = true },
                new SilkHeartControlTag { Info = new() { WarpSceneName = SceneNames.Ward_02, PlayerDataBoolName = nameof(PlayerData.wardBossDefeated) } }
            ],
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Silk_Heart__Unravelled,
            SceneName = SceneNames.Ward_02,
            X = 50.5f,
            Y = 7.5f,
            Managed = false,
            ForceDefaultContainer = true,
            Tags = [new SilkHeartMemoryReturnTag { SceneName = SceneNames.Ward_02, SilkHeartObjectName = "Boss Scene Parent/Silk Heart" }]
        }
    };


    public static Location Silkspear => CreateWeaverCorpseLocation(
        LocationNames.Silkspear,
        SceneNames.Mosstown_02
    );

    public static Location Thread_Storm => CreateWeaverCorpseLocation(
        LocationNames.Thread_Storm,
        SceneNames.Greymoor_22
    );

    public static Location Sharpdart => CreateWeaverCorpseLocation(
        LocationNames.Sharpdart,
        SceneNames.Crawl_05,
        spriteObjectPath: "Ability Scene (2)/Burst Deactivate"
    );

    public static Location Swift_Step => CreateWeaverCorpseLocation(
        LocationNames.Swift_Step,
        SceneNames.Bone_East_05,
        spriteObjectPath: "Ability Scene (1)/Burst Deactivate"
    );

    public static Location Cling_Grip => CreateWeaverCorpseLocation(
        LocationNames.Cling_Grip,
        SceneNames.Shellwood_10,
        spriteObjectPath: "Ability Scene (1)/Burst Deactivate"
    );

    public static Location Clawline => CreateWeaverCorpseLocation(
        LocationNames.Clawline,
        SceneNames.Under_18,
        spriteObjectPath: "Ability Scene/Burst Deactivate/Scenery"
    );

    public static Location Silk_Soar => CreateWeaverCorpseLocation(
        LocationNames.Silk_Soar,
        SceneNames.Abyss_08,
        spriteObjectPath: "weaver_spire_base control/Burst Deactivate"
    ).WithTag(
        new RemoveComponentTag<PlayMakerFSM>()
        {
            SceneName = SceneNames.Abyss_08,
            ObjectName = "weaver_spire_base control"
        }
    );

    public static Location Elegy_of_the_Deep => new DualLocation()
    {
        SceneName = SceneNames.Tut_04,
        Name = LocationNames.Elegy_of_the_Deep,
        Test = new QuestCompletionBool(Quests.Black_Thread_Pt4_Return),
        TrueLocation = new CoordinateLocation()
        {
            SceneName = SceneNames.Tut_04,
            Name = LocationNames.Elegy_of_the_Deep,
            X = 37.90f,
            Y = 6.57f,
            Managed = false
        },
        FalseLocation = new ElegyOfTheDeepLocation()
        {
            SceneName = SceneNames.Tut_04,
            Name = LocationNames.Elegy_of_the_Deep,
        }
    };

    public static Location Needolin => new DualLocation
    {
        Name = LocationNames.Needolin,
        Test = new PDBool(nameof(PlayerData.spinnerDefeated)),
        SceneName = SceneNames.Belltown_Shrine,
        FlingType = Enums.FlingType.Everywhere,
        FalseLocation = new WidowLocation 
        {
            Name = LocationNames.Needolin,
            SceneName = SceneNames.Belltown_Shrine,
            FlingType = Enums.FlingType.DirectDeposit,
        },
        TrueLocation = new CoordinateLocation
        {
            Name = LocationNames.Needolin,
            SceneName = SceneNames.Belltown_Shrine,
            FlingType = Enums.FlingType.Everywhere,
            X = 55.2f,
            Y = 8.6f,
            ForceDefaultContainer = true,
            Managed = false,
        },
    };
    
    public static Location Beastling_Call => new BeastlingCallLocation()
    {
        SceneName = SceneNames.Bellway_Centipede_Arena,
        Name = LocationNames.Beastling_Call,
    };
}
