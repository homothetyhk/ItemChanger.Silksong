using HutongGames.PlayMaker;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Mooshka's Silk Spool reward in Blasted Steps (12 rescued fleas).
/// </summary>
public class MooshkaSpoolLocation : MooshkaLocation
{
    protected override string NpcObjectName => JudgeNpcName;

    protected override void HookDialogue(PlayMakerFSM fsm)
    {
        DisableEndDialogueReturns(fsm.MustGetState("End Dlg 2"));

        FsmState awardState = fsm.MustGetState("Award Spool Piece");
        awardState.isSequence = true;
        awardState.Actions = [];
        awardState.AddAction(CreateEndDialogue(returnControl: false, returnHud: false));
        awardState.AddLambdaMethod(finish =>
        {
            PlayerData.instance.MetCaravanTroupeLeaderJudge = true;
            this.CreateGiveAllDelegate(fsm.transform).Invoke(finish);
        });
        awardState.AddTransition("FINISHED", "Restart Interactible");

        HookEndDlgRefresh(fsm, () => PlayerData.instance.MetCaravanTroupeLeaderJudge && !Placement!.AllObtained());
    }
}
