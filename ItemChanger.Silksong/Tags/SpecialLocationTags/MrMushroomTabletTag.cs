using HutongGames.PlayMaker;
using ItemChanger.Locations;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;
using Newtonsoft.Json;
using QuestPlaymakerActions;
using Silksong.FsmUtil;

namespace ItemChanger.Silksong.Tags.SpecialLocationTags;

/// <summary>
/// Adjusts the Mr Mushroom riddle tablet's Inspection FSM in Aqueduct_05 so that
/// Passing of the Age quest state cannot hide the ItemChanger location.
/// Keeps the vanilla Act 3 (blackThreadWorld) gate intact.
/// </summary>
[LocationTag]
public class MrMushroomTabletTag : Tag
{
    [JsonIgnore] private Location? _location;

    protected override void DoLoad(TaggableObject parent)
    {
        _location = (parent as Location)!;
        Using(new FsmEditGroup()
        {
            { new FsmId(_location.UnsafeSceneName, "Mr Mushroom Tablet", "Inspection"), PatchInspection }
        });
    }

    protected override void DoUnload(TaggableObject parent)
    {
        _location = null;
    }

    private static void PatchInspection(PlayMakerFSM fsm)
    {
        // In vanilla, Idle checks blackThreadWorld (isFalse -> CANCEL -> Inactive)
        // and CheckQuestState on "Mr Mushroom" (Tracked/Completed -> CANCEL -> Inactive).
        // Strip CheckQuestState so ItemChanger's obtained state is the only completion gate.
        FsmState idle = fsm.MustGetState("Idle");
        idle.RemoveActionsOfType<CheckQuestState>();
    }
}
