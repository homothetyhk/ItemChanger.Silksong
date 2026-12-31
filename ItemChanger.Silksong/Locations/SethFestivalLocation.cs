using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Locations;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Shrine Guardian Seth's Guardian's Memento reward in <c>Aqueduct_05_festival</c>.
/// </summary>
public class SethFestivalLocation : AutoLocation
{
    public const string SethObjectName = "Seth Sit NPC Fleatopia";
    public const string DialogueFsmName = "Dialogue";

    protected override void DoLoad()
    {
        Using(new FsmEditGroup()
        {
            { new(UnsafeSceneName, SethObjectName, DialogueFsmName), HookSeth },
        });
    }

    protected override void DoUnload() { }

    private void HookSeth(PlayMakerFSM fsm)
    {
        FsmState convoChoice = fsm.MustGetState("Convo Choice");
        if (convoChoice.Actions.Length < 4
            || convoChoice.Actions[2] is not SavedItemCanGetMore
            || convoChoice.Actions[3] is not BoolFlip)
        {
            throw new InvalidOperationException(
                $"Unexpected action layout in {SethObjectName}/{DialogueFsmName} 'Convo Choice' state.");
        }

        convoChoice.RemoveAction(3); // BoolFlip(Memento Collected)
        convoChoice.RemoveAction(2); // SavedItemCanGetMore(Memento Seth)
        convoChoice.InsertMethod(2, () =>
        {
            if (fsm.GetBoolVariable("Memento Collected") is { } mementoCollected)
            {
                mementoCollected.Value = Placement!.AllObtained();
            }
        });

        FsmState endDialogue = fsm.MustGetState("End Dialogue");
        endDialogue.isSequence = true;
        endDialogue.InsertLambdaMethod(0, (Action finish) =>
        {
            FsmBool? awardMemento = fsm.GetBoolVariable("Award Memento");
            if (awardMemento?.Value == true && !Placement!.AllObtained())
            {
                awardMemento.Value = false;
                Action giveAll = () => this.CreateGiveAllDelegate(fsm.transform).Invoke(finish);
                if (fsm.TryGetComponent(out PlayMakerNPC npc))
                {
                    npc.CloseDialogueBox(returnControl: false, returnHud: false, onBoxHidden: giveAll);
                }
                else if (UnityEngine.Object.FindFirstObjectByType<DialogueBox>() != null)
                {
                    DialogueBox.EndConversation(returnHud: false, onBoxHidden: giveAll);
                }
                else
                {
                    giveAll();
                }
            }
            else
            {
                finish();
            }
        });

        FsmState awardState = fsm.MustGetState("Award Memento?");
        awardState.RemoveActionsOfType<CollectableItemCollect>();
    }
}
