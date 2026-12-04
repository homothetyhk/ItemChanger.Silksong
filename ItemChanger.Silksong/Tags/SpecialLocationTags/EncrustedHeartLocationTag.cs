using Benchwarp.Data;
using HutongGames.PlayMaker;
using ItemChanger.Placements;
using ItemChanger.Silksong.RawData;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;
using PrepatcherPlugin;
using Silksong.FsmUtil;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Tags.SpecialLocationTags;

[LocationTag]
public class EncrustedHeartLocationTag : Tag, IActionOnContainerReplaceTag, IActionOnDirectFlingTag
{
    protected override void DoLoad(TaggableObject parent) => Using(new FsmEditGroup { { new(SceneNames.Coral_Tower_01, "before", "activate memory on tool pickup"), ModifyFsm } });

    private const string ALT_PICKED_UP = "IC - PICKED UP";
    private const string ALT_PICK_UP = "IC - PICK UP";

    private void ModifyFsm(PlayMakerFSM fsm)
    {
        // The memory is only accessible once the player has picked up the Conchcutter item, but that might also be randomized.
        // This hook won't have the desired effect if someone adds a new shiny to the room somewhere, but this is only a cosmetic failure if so.
        // If someone removes the Conchcutter object entirely without a placement, it'll block access to the memory, but that's some other dev's fault.
        if (!SilksongHost.Instance.ActiveProfile!.TryGetPlacement(LocationNames.Conchcutter, out Placement? pmt))
            return;

        FsmState state1 = fsm.MustGetState("State 1");
        state1.RemoveTransitions();
        state1.AddTransition(ALT_PICKED_UP, "Picked Up");
        state1.AddTransition(ALT_PICK_UP, "Pick Up");

        // Do not block access to the memory fight if someone has configured a cost here.
        if (pmt.GetPlacementAndLocationTags().Any(t => t is CostTag) || pmt.CheckVisitedAny(Enums.VisitState.ObtainedAnyItem))
            state1.AddMethod(_ => fsm.SendEvent(ALT_PICKED_UP));
        else
            // If there's no cause, unlock the memory after all the items are obtained.
            state1.AddMethod(() =>
            {
                if (pmt.AllObtained())
                    fsm.SendEvent(ALT_PICK_UP);
            }, everyFrame: true);
    }

    // Make sure `coralKingHeartAppeared` is set if we do not load the original shiny.
    public void OnDirectFling() => PlayerDataAccess.coralKingHeartAppeared = true;
    public void OnReplace(Scene scene, GameObject newContainer) => PlayerDataAccess.coralKingHeartAppeared = true;
}
