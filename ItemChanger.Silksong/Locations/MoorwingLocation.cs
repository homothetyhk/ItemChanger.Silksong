using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Locations;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;
using Silksong.FsmUtil.Actions;

namespace ItemChanger.Silksong.Locations;

public class MoorwingLocation : ContainerLocation
{
    public string DeathScene = "";

    protected override void DoLoad()
    {
        Using(new FsmEditGroup { { new("*", "Vampire Gnat", "Control"), RecordDeathScene } });
        Using(new FsmEditGroup { { new("*", "Vampire Gnat Corpse(Clone)", "Death"), ForceMoorwingDrop } });
    }

    protected override void DoUnload() { }

    // Force respawns to occur in the scene where Moorwing died.
    private void RecordDeathScene(PlayMakerFSM fsm) => fsm.gameObject.GetComponent<HealthManager>().OnDeath += () => DeathScene = GameManager.instance.sceneName;

    private void ForceMoorwingDrop(PlayMakerFSM fsm)
    {
        // Moorwing only drops in Greymoor_08 by default. Override that check and use our own fling logic.
        FsmState awardState = fsm.MustGetState("Award Shard?");
        SetParent action = awardState.GetFirstActionOfType<SetParent>()!;
        GameObject shiny = action.gameObject.GetSafe(action);
        awardState.Actions = [new LambdaAction { Method = FlingItems }];

        void FlingItems()
        {
            shiny.transform.SetParent(null);

            GetContainer(fsm.gameObject.scene, out var container, out var info);
            if (!DelayedShinyLocation.MaybeFlingItems(shiny.transform.position, container, info))
            {
                if (container.Name == ContainerNames.Shiny)
                {
                    container.ModifyContainerInPlace(shiny, info);
                    shiny.SetActive(true);
                }
                else
                    this.ReplaceContainer(container, info, shiny).SetActive(true);
            }
        }
    }
}
