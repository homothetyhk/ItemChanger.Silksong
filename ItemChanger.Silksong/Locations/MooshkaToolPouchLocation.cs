using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Mooshka's Tool Pouch reward in Fleatopia (22 rescued fleas).
/// </summary>
public class MooshkaToolPouchLocation : MooshkaLocation
{
    protected override string NpcObjectName => FleatopiaNpcName;

    protected override void HookDialogue(PlayMakerFSM fsm)
    {
        DisableEndDialogueReturns(fsm.MustGetState("End Dlg 2"));

        FsmState awardState = fsm.MustGetState("Award Tool Pouch");
        awardState.isSequence = true;
        // Remove vanilla upgrade_tool_pouch RunFSM template and trailing Wait;
        // keep SetBoolValue("Activated", true) and SetBoolValue("Just Gave Tool Pouch", true).
        awardState.RemoveActionsOfType<RunFSM>();
        awardState.RemoveActionsOfType<Wait>();
        awardState.AddAction(CreateEndDialogue(returnControl: false, returnHud: false));
        awardState.AddLambdaMethod(this.CreateGiveAllDelegate(fsm.transform));
        awardState.AddAction(CreateEndDialogue(returnControl: true, returnHud: true));

        HookEndDlgRefresh(fsm, () => (fsm.GetBoolVariable("Activated")?.Value ?? false) && !Placement!.AllObtained());
    }
}
