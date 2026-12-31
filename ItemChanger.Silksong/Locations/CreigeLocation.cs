using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Locations;
using ItemChanger.Silksong.Extensions;
using ItemChanger.Silksong.RawData;
using QuestPlaymakerActions;
using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Location for the Crafting Kit granted by Creige after completing Crawbug Clearing.
/// </summary>
public class CreigeLocation : AutoLocation
{
    protected override void DoLoad()
    {
        Using(new FsmEditGroup()
        {
            { new(SceneName!, "HH Bartender", "Dialogue"), HookCreige },
        });
    }

    protected override void DoUnload() { }

    private void HookCreige(PlayMakerFSM fsm)
    {
        // Close the preceding text box before showing item popups while Quest Complete Prompt keeps EndQuest intact.
        FsmState rewardState = fsm.MustGetState("Quest Reward");
        rewardState.isSequence = true;
        rewardState.RemoveActionsOfType<GetQuestReward>();
        rewardState.RemoveActionsOfType<SavedItemGet>();
        rewardState.InsertAction(0, new EndDialogue()
        {
            ReturnControl = false,
            ReturnHUD = false,
            Target = new FsmOwnerDefault() { OwnerOption = OwnerDefaultOption.UseOwner },
            UseChildren = false,
        });
        rewardState.InsertLambdaMethod(1, this.CreateGiveAllDelegate(fsm.transform));

        // Hook End Dialogue because every conversation path (including the nectar turn-in) terminates there.
        FsmState endDialogue = fsm.MustGetState("End Dialogue");
        int endDialogueIdx = Array.FindIndex(endDialogue.Actions, a => a is EndDialogue);
        if (endDialogueIdx < 0)
            throw new InvalidOperationException("End Dialogue state is missing EndDialogue action.");
        endDialogue.isSequence = true;
        endDialogue.InsertLambdaMethod(endDialogueIdx, finish =>
        {
            if (CrawbugClearingCompleted() && !Placement!.AllObtained())
            {
                bool invoked = false;
                void GiveOnce()
                {
                    if (invoked) return;
                    invoked = true;
                    this.CreateGiveAllDelegate(fsm.transform).Invoke(finish);
                }

                if (UObject.FindFirstObjectByType<DialogueBox>(UnityEngine.FindObjectsInactive.Include) == null)
                    GiveOnce();
                else if (fsm.TryGetComponent(out PlayMakerNPC npc))
                    npc.CloseDialogueBox(returnControl: false, returnHud: false, onBoxHidden: GiveOnce);
                else
                    DialogueBox.EndConversation(returnHud: false, onBoxHidden: GiveOnce);
            }
            else
            {
                finish();
            }
        });
    }

    // The FSM gates the reward on Crow Feathers (the second step of Crawbug Clearing), not Crow Feathers Pre.
    private static bool CrawbugClearingCompleted() =>
        QuestManager.TryGetFullQuestBase(Quests.Crow_Feathers, out FullQuestBase quest)
        && quest.IsCompleted;
}
