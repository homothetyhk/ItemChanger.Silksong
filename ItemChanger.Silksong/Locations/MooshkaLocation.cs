using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Locations;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Shared helpers for Fleamaster Mooshka's flea-count-gated reward locations.
/// </summary>
public abstract class MooshkaLocation : AutoLocation
{
    protected const string JudgeNpcName = "Caravan Troupe Leader Judge NPC";
    protected const string FleatopiaNpcName = "Caravan Troupe Leader Fleatopia NPC";

    protected abstract string NpcObjectName { get; }

    protected override void DoLoad()
    {
        Using(new FsmEditGroup()
        {
            { new(UnsafeSceneName, NpcObjectName, "Dialogue"), HookDialogue },
        });
    }

    protected override void DoUnload() { }

    protected abstract void HookDialogue(PlayMakerFSM fsm);

    protected static EndDialogue CreateEndDialogue(bool returnControl, bool returnHud) => new()
    {
        ReturnControl = returnControl,
        ReturnHUD = returnHud,
        Target = new FsmOwnerDefault() { OwnerOption = OwnerDefaultOption.UseOwner },
        UseChildren = false,
    };

    protected static void DisableEndDialogueReturns(FsmState state)
    {
        EndDialogue? endDialogue = state.GetFirstActionOfType<EndDialogue>();
        if (endDialogue != null)
        {
            endDialogue.ReturnControl = false;
            endDialogue.ReturnHUD = false;
        }
    }

    /// <summary>
    /// Grants refreshed persistent items at the start of "End Dlg" before restoring HUD and control.
    /// </summary>
    protected void HookEndDlgRefresh(PlayMakerFSM fsm, Func<bool> shouldRefresh)
    {
        FsmState endDlg = fsm.MustGetState("End Dlg");
        endDlg.isSequence = true;
        endDlg.InsertLambdaMethod(0, finish =>
        {
            if (!shouldRefresh())
            {
                finish();
                return;
            }

            Action giveAll = () => this.CreateGiveAllDelegate(fsm.transform).Invoke(finish);
            if (fsm.TryGetComponent(out PlayMakerNPC npc))
            {
                npc.CloseDialogueBox(returnControl: false, returnHud: false, onBoxHidden: giveAll);
            }
            else
            {
                giveAll();
            }
        });
    }
}
