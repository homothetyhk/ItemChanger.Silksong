using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Locations;

public class CrownFragmentLocation : DelayedShinyLocation
{
    protected override void DoLoad()
    {
        base.DoLoad();
        Using(new FsmEditGroup { { new(SceneName!, "Corpse Skull King SkullFragment", "Death"), ForceCrownFragment } });
    }

    // Always spawn the Crown Fragment holder, ignore the Beast Shard holder.
    private void ForceCrownFragment(PlayMakerFSM fsm) => fsm.MustGetState("Black Thread?").InsertMethod(0, _ => fsm.SendEvent("FINISHED"));
}
