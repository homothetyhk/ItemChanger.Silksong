using Benchwarp.Data;
using ItemChanger.Placements;
using ItemChanger.Serialization;
using ItemChanger.Silksong.RawData;
using PrepatcherPlugin;

namespace ItemChanger.Silksong.Locations.MultiLocationEnums;

public enum MoorwingState
{
    Alive,
    DeadInGreymoor08Land,
    DeadInGreymoor08Water,
    DeadInGreymoor05,
}

public class MoorwingStateProvider : IValueProvider<MoorwingState>
{
    public MoorwingState Value
    {
        get
        {
            if (!PlayerDataAccess.defeatedVampireGnatBoss)
                return MoorwingState.Alive;

            SilksongHost.Instance.ActiveProfile!.TryGetPlacement(LocationNames.Beast_Shard__Moorwing, out Placement? placement);
            var multiPlacement = (MultiPlacement<MoorwingState>)placement!;
            string deathScene = ((MoorwingLocation)multiPlacement.Locations[MoorwingState.Alive]).DeathScene;
            if (deathScene == SceneNames.Greymoor_08)
                return PlayerDataAccess.VampireGnatCorpseInWater ? MoorwingState.DeadInGreymoor08Water : MoorwingState.DeadInGreymoor08Land;
            else
                return MoorwingState.DeadInGreymoor05;
        }
    }
}
