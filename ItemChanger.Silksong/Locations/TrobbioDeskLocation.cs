using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Locations;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;
using TeamCherry.Localization;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Location for the Red Quill (Act 2) or Purple Quill (Act 3) on Trobbio's desk
/// in Library_13b ("Desk Inspect and Quill").
/// </summary>
public class TrobbioDeskLocation : AutoLocation
{
    private const string DeskObjectName = "Desk Inspect and Quill";
    private const string DeskFsmName = "FSM";
    private const string PickupFsmName = "FSM";
    private const string ShowCollectableEvent = "IC_SHOW_COLLECTABLE_QUILL";

    /// <summary>2 for Red Quill (Act 2), 3 for Purple Quill (Act 3).</summary>
    public required int Act { get; init; }

    private string PickupObjectName => Act == 2
        ? "Collectable Item Pickup - Quill Red"
        : "Collectable Item Pickup - Quill Purple";

    protected override void DoLoad()
    {
        if (Act is not (2 or 3))
        {
            throw new InvalidOperationException($"{nameof(TrobbioDeskLocation)} requires {nameof(Act)} to be 2 or 3, got {Act}.");
        }

        Using(new FsmEditGroup()
        {
            { new(UnsafeSceneName, DeskObjectName, DeskFsmName), ModifyDeskFsm },
            { new(UnsafeSceneName, PickupObjectName, PickupFsmName), ModifyPickupFsm },
        });
    }

    protected override void DoUnload()
    {
    }

    private void ModifyDeskFsm(PlayMakerFSM fsm)
    {
        FsmState waitState = fsm.MustGetState("Wait");
        if (waitState.Transitions.All(t => t.EventName != ShowCollectableEvent))
        {
            waitState.AddTransition(ShowCollectableEvent, "Show Collectable Quill");
        }

        // Bypass QuillState/hasQuill checks for this act using Placement.AllObtained().
        int insertIndex = waitState.IndexFirstActionOfType<BoolTestMulti>() + 1;
        waitState.InsertMethod(insertIndex, () =>
        {
            bool isAct3 = PlayerData.instance.blackThreadWorld;
            if ((Act == 3) != isAct3) return;

            fsm.SendEvent(Placement!.AllObtained()
                ? (Act == 2 ? "ACT 2 COLLECTED" : "ACT 3 COLLECTED")
                : ShowCollectableEvent);
        });

        string thisCollectedName = Act == 2 ? "Collected Act 2" : "Collected Act 3";
        string otherCollectedName = Act == 2 ? "Collected Act 3" : "Collected Act 2";
        FsmState thisCollected = fsm.MustGetState(thisCollectedName);
        FsmState otherCollected = fsm.MustGetState(otherCollectedName);
        FsmState enableDesk = fsm.MustGetState("Enable Desk");

        // Move the shared hasQuill write onto the sibling act so an unrandomized act
        // retains vanilla behavior while randomized acts avoid overwriting it.
        int hasQuillIndex = enableDesk.IndexFirstActionMatching(a =>
            a is HutongGames.PlayMaker.Actions.SetPlayerDataBool b
            && b.boolName?.Value == nameof(PlayerData.hasQuill));
        if (hasQuillIndex >= 0)
        {
            FsmStateAction hasQuillAction = enableDesk.Actions[hasQuillIndex];
            enableDesk.RemoveAction(hasQuillIndex);
            otherCollected.AddAction(hasQuillAction);
        }

        thisCollected.RemoveFirstActionMatching(a =>
            a is HutongGames.PlayMaker.Actions.SetPlayerDataInt s
            && s.intName?.Value == nameof(PlayerData.QuillState));
        thisCollected.RemoveFirstActionMatching(a =>
            a is HutongGames.PlayMaker.Actions.SetPlayerDataBool b
            && b.boolName?.Value == nameof(PlayerData.hasQuill));

        // Hide Interactive Quills here because GiveAll replaces the self-hiding DoPickup.
        enableDesk.InsertMethod(0, () =>
        {
            if (PlayerData.instance.blackThreadWorld == (Act == 3))
            {
                fsm.transform.Find("Interactive Quills")?.gameObject.SetActive(false);
            }
        });
    }

    private void ModifyPickupFsm(PlayMakerFSM fsm)
    {
        FsmState pickUpState = fsm.MustGetState("Pick Up?");
        if (pickUpState.GetFirstActionOfType<DialogueYesNoItemV6>() is { } yesNo)
        {
            if (yesNo.WillGetItem != null)
            {
                yesNo.WillGetItem.Value = null;
            }

            pickUpState.InsertMethod(0, () =>
            {
                string uiName = Placement!.GetUIName();
                string prompt = Language.Get("TAKE_ITEM_PROMPT", "UI");
                yesNo.BoxLabel = new FsmString
                {
                    UseVariable = false,
                    Value = prompt.Contains("{0}") ? string.Format(prompt, uiName) : $"Take {uiName}?",
                };
            });
        }

        FsmState doPickupState = fsm.MustGetState("Do Pickup");
        doPickupState.isSequence = true;
        doPickupState.Actions =
        [
            new EndDialogue()
            {
                ReturnControl = false,
                ReturnHUD = false,
                Target = new FsmOwnerDefault() { OwnerOption = OwnerDefaultOption.UseOwner },
                UseChildren = false,
            }
        ];
        doPickupState.InsertLambdaMethod(1, finish =>
        {
            this.CreateGiveAllDelegate(fsm.transform).Invoke(finish);
        });

        FsmState deactivateState = fsm.MustGetState("Deactivate");
        deactivateState.AddMethod(() =>
        {
            PlayMakerFSM? deskFsm = fsm.transform.parent?.parent?.gameObject.GetFsm(DeskFsmName);
            deskFsm?.SendEvent("QUILL COLLECTED");
        });
    }
}
