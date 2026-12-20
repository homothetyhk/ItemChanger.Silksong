using ItemChanger.Serialization;
using PrepatcherPlugin;

namespace ItemChanger.Silksong.Locations.MultiLocationEnums;

public enum LaceTowerState
{
    Undefeated,
    Defeated,
    DefeatedAct3
}

public class LaceTowerStateProvider : IValueProvider<LaceTowerState>
{
    public LaceTowerState Value
    {
        get
        {
            if (!PlayerDataAccess.defeatedLaceTower)
                return LaceTowerState.Undefeated;
            else
                return PlayerDataAccess.blackThreadWorld ? LaceTowerState.DefeatedAct3 : LaceTowerState.Defeated;
        }
    }
}
