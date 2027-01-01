using Benchwarp.Data;
using ItemChanger.Locations;
using ItemChanger.Serialization;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Costs;
using ItemChanger.Silksong.Locations;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Tags;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseLocationList
{
    public static Location Pale_Oil__Fleatopia => new FleaPinataLocation()
    {
        Name = LocationNames.Pale_Oil__Fleatopia,
        SceneName = SceneNames.Aqueduct_05_festival,
        ObjectName = FleaPinataLocation.FinalPickupObjectPath,
        FlingType = Enums.FlingType.Everywhere,
        Correction = default,
        // Force Shiny so ObjectLocation modifies Collectable Item Pickup Reward 3 in place,
        // keeping Rewards FSM's GameObjectIsActive reference and OnPickupEnd -> ITEM GRABBED.
        Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny, Force = true }],
    };

    public static Location Hermit_s_Soul => new DualLocation()
    {
        Name = LocationNames.Hermit_s_Soul,
        TrueLocation = new CoordinateLocation()
        {
            Name = LocationNames.Hermit_s_Soul,
            SceneName = SceneNames.Belltown_basement_03,
            X = 97.38f,
            Y = 102.57f,
            Managed = false,
        },
        FalseLocation = new BellHermitLocation()
        {
            SceneName = SceneNames.Belltown_basement_03,
            Name = LocationNames.Hermit_s_Soul,
        },
        Test = new Disjunction(
            new PDBool(nameof(PlayerData.blackThreadWorld)), new PDBool(nameof(PlayerData.soulSnareReady))
        ),
    };

    public static Location Maiden_s_Soul => new DualLocation()
    {
        Name = LocationNames.Maiden_s_Soul,
        SceneName = SceneNames.Bonetown,
        Test = new Disjunction(
            new PDBool(nameof(PlayerData.blackThreadWorld)), new PDBool(nameof(PlayerData.soulSnareReady))
        ),
        TrueLocation = new CoordinateLocation()
        {
            Name = LocationNames.Maiden_s_Soul,
            SceneName = SceneNames.Bonetown,
            X = 72.07f,
            Y = 7.56f,
            Managed = false,
        },
        FalseLocation = new ChapelMaidLocation()
        {
            SceneName = SceneNames.Bonetown,
            Name = LocationNames.Maiden_s_Soul,
        },
    };

    public static Location Seeker_s_Soul => new ObjectLocation
    {
        Name = LocationNames.Seeker_s_Soul,
        SceneName = SceneNames.Shadow_Bilehaven_Room,
        ObjectName = "Group/Collectable Item Pickup (1)",
        Correction = new(0, -1.5f),
        Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
    };

    public static Location Steel_Spines => new DualLocation()
    {
        Name = LocationNames.Steel_Spines,
        SceneName = SceneNames.Dust_Shack,
        Test = new PDBool(nameof(PlayerData.blackThreadWorld)),
        FalseLocation = new BenjinAndCrullSpinesLocation()
        {
            Name = LocationNames.Steel_Spines,
            SceneName = SceneNames.Dust_Shack,
            Tags = [new DefaultCostTag() { Cost = new RosaryCost(160), Inherent = false }]
        },
        TrueLocation = new ObjectLocation()
        {
            Name = LocationNames.Steel_Spines,
            SceneName = SceneNames.Dust_Shack,
            ObjectName = "Collectable Item Extractor Pins",
            FlingType = Enums.FlingType.Everywhere,
            Correction = default,
            Tags = [new OriginalContainerTag() { ContainerType = ContainerNames.Shiny }]
        }
    };
}
