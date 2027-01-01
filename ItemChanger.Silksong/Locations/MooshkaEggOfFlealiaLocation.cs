using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Enums;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;
using Silksong.FsmUtil.Actions;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Mooshka's Egg of Flealia reward in Fleatopia (30 rescued fleas).
/// </summary>
public class MooshkaEggOfFlealiaLocation : MooshkaLocation
{
    protected override string NpcObjectName => FleatopiaNpcName;

    protected override void HookDialogue(PlayMakerFSM fsm)
    {
        void ReplaceHasFleaCharmCheck(string stateName)
        {
            fsm.MustGetState(stateName).ReplaceFirstActionOfType<CheckIfToolUnlocked>(new LambdaAction
            {
                Method = () =>
                {
                    if (fsm.GetBoolVariable("Has Flea Charm") is { } v)
                    {
                        v.Value = Placement!.CheckVisitedAny(VisitState.ObtainedAnyItem);
                    }
                },
            });
        }

        ReplaceHasFleaCharmCheck("Met?");
        ReplaceHasFleaCharmCheck("Should Wave?");

        DisableEndDialogueReturns(fsm.MustGetState("End Dlg 3"));

        FsmState awardState = fsm.MustGetState("Award Flea Charm");
        awardState.isSequence = true;
        awardState.Actions = [];
        awardState.AddAction(CreateEndDialogue(returnControl: false, returnHud: false));
        awardState.AddLambdaMethod(this.CreateGiveAllDelegate(fsm.transform));

        HookEndDlgRefresh(fsm, () =>
            (fsm.GetBoolVariable("All Fleas Collected")?.Value ?? false)
            && Placement!.CheckVisitedAny(VisitState.ObtainedAnyItem)
            && !Placement!.AllObtained());
    }
}
