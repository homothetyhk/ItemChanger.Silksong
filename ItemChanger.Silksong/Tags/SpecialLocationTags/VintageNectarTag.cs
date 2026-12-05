using Benchwarp.Data;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Locations;
using ItemChanger.Silksong.RawData;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;
using QuestPlaymakerActions;
using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Tags.SpecialLocationTags;

[LocationTag]
public class VintageNectarTag : Tag
{
    private Location? _location;

    protected override void DoLoad(TaggableObject parent)
    {
        Using(new FsmEditGroup { { new(SceneNames.Halfway_01, "HH Bartender", "Dialogue"), ModifyCreigeDialogue } });
        _location = (parent as Location);
    }

    protected override void DoUnload(TaggableObject parent) => _location = null;

    private void ModifyCreigeDialogue(PlayMakerFSM fsm)
    {
        FsmState nectar = fsm.MustGetState("Nectar?");

        // Disable all checks related to obtaining or giving the nectar away; player may have obtained it elsewhere.
        // TODO: May require consolidation with https://github.com/homothetyhk/ItemChanger.Silksong/pull/212.
        nectar.GetActionsOfType<CheckQuestState>().FirstOrDefault(c => c.Quest.Value.name == Quests.Great_Gourmand)?.CompletedEvent = FsmEvent.GetFsmEvent("");
        nectar.GetFirstActionOfType<CollectableItemGetData>()?.enabled = false;
        nectar.GetActionsOfType<PlayerDataVariableTest>().FirstOrDefault(p => p.VariableName.Value == nameof(PlayerData.GourmandGivenNectar))?.enabled = false;
        nectar.InsertMethod(_ =>
        {
            // Insert our own check for the placement being checked.
            if (_location?.Placement?.CheckVisitedAny(Enums.VisitState.ObtainedAnyItem) is true)
                fsm.SendEvent("CANCEL");
        }, 5);
    }
}
