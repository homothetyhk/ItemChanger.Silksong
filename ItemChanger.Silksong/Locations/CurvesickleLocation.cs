using Benchwarp.Data;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Extensions;
using ItemChanger.Locations;
using Silksong.FsmUtil;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Locations;

public class CurvesickleLocation : ObjectLocation
{
    protected override void DoLoad()
    {
        base.DoLoad();

        Using(new FsmEditGroup() { { new(SceneNames.Bone_East_22, "Mottled Ant Child NPC", "Dialogue"), EditNpc } });
        Using(new HarmonyPatchGroup() { typeof(Patches) });
        Using(new SceneEditGroup() { { SceneNames.Bone_East_22, PatchHitSequence } });
    }

    private void PatchHitSequence(Scene scene) => scene.FindGameObject("Target States/Targets/Target Sequence")!.AddComponent<CurveclawHitSequence>();

    private void EditNpc(PlayMakerFSM fsm)
    {
        FsmState giveState = fsm.MustGetState("Give Tool?");
        DialogueYesNoItemV2? action = giveState.GetFirstActionOfType<DialogueYesNoItemV2>();
        giveState.InsertMethod(0, _ =>
        {
            // Update the UI to request Curvesickle if the user already has it.
            // Curveclaw still works because it's "locked", not spent, but that's confusing.
            ToolItem curvesickle = ToolItemManager.GetToolByName("Curve Claws Upgraded");
            if (curvesickle.GetSavedAmount() > 0)
                action?.RequiredItem.Value = curvesickle;
        });

        // Don't actually surrender Curveclaw.
        fsm.MustGetState("Hornet Give").GetFirstActionOfType<SetToolLocked>()?.enabled = false;
    }

    [HarmonyPatch]
    private static class Patches
    {
        [HarmonyPatch(typeof(HitSequence), nameof(HitSequence.OnObjHit))]
        [HarmonyPrefix]
        private static bool OnObjHit(HitSequence __instance, ref int index, ref HitInstance hitInstance)
        {
            if (__instance.gameObject.GetComponent<CurveclawHitSequence>() == null)
                return true;

            // The hit sequence checks for Curveclaw specifically. We disable that check, and instead check for Curveclaw OR Curvesickle.
            // If our check fails, abort the sequence. Otherwise, fall back to the vanilla implementation.
            __instance.requireHitWith = null;
            ToolItem curveclaw = ToolItemManager.GetToolByName("Curve Claws");
            ToolItem curvesickle = ToolItemManager.GetToolByName("Curve Claws Upgraded");
            if (!__instance.isComplete && hitInstance.IsFirstHit && hitInstance.RepresentingTool != curveclaw && hitInstance.RepresentingTool != curvesickle)
            {
                __instance.CancelSequence();
                return false;
            }

            return true;
        }
    }

    private class CurveclawHitSequence : MonoBehaviour { }
}
