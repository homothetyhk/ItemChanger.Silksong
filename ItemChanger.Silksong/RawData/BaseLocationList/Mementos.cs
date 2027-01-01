using Benchwarp.Data;
using ItemChanger.Locations;
using ItemChanger.Serialization;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Locations;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Tags;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseLocationList
{
    public static Location Grey_Memento => new DualLocation
    {
        Name = LocationNames.Grey_Memento,
        SceneName = SceneNames.Coral_39,
        Test = new PDBool(nameof(PlayerData.defeatedGreyWarrior)),
        FalseLocation = new DelayedShinyLocation
        {
            Name = LocationNames.Grey_Memento,
            SceneName = SceneNames.Coral_39,
            ObjectName = "Coral Warrior Grey/Corpse Coral Warrior Grey(Clone)/Collectable Item Pickup",
            Correction = default,
            GiveEarly = new BoxedBool { Value = false },
            WaitFrames = 3,  // Corpse doesn't immediately spawn.
            Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
        },
        TrueLocation = new ObjectLocation
        {
            Name = LocationNames.Grey_Memento,
            SceneName = SceneNames.Coral_39,
            ObjectName = "Collectable Item Pickup",
            Correction = default,
            Tags = [new OriginalContainerTag { ContainerType = ContainerNames.Shiny, Force = true }]
        }
    };

    public static Location Hunter_s_Memento => new DualLocation
    {
        Name = LocationNames.Hunter_s_Memento,
        SceneName = SceneNames.Halfway_01,
        Test = new PDBool(nameof(PlayerData.nuuMementoAwarded)),
        TrueLocation = new CoordinateLocation()
        {
            SceneName = SceneNames.Halfway_01,
            Name = LocationNames.Hunter_s_Memento,
            X = 26.92f,
            Y = 20.57f,
            Managed = false,
            ForceDefaultContainer = true,
        },
        FalseLocation = new NuuMementoLocation()
        {
            RequiredBossKills = 30,
            SceneName = SceneNames.Halfway_01,
            Name = LocationNames.Hunter_s_Memento
        }
    };

    public static Location Surface_Memento => new SurfaceMementoLocation
    {
        Name = LocationNames.Surface_Memento,
        SceneName = SceneNames.Abandoned_town,
        ObjectName = "Memory Group/abandoned_town_memento_dropper/collectable item fall/Collectable Item Pickup",
        FlingType = Enums.FlingType.Everywhere,
        Correction = default
    };
}