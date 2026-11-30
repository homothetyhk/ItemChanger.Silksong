using GlobalEnums;
using HutongGames.PlayMaker;
using ItemChanger.Extensions;
using PrepatcherPlugin;
using Silksong.FsmUtil;
using UnityEngine;
using UnityEngine.SceneManagement;
using HelperExtensions = Silksong.UnityHelper.Extensions.UnityExtensions;

namespace ItemChanger.Silksong.Locations;

public class RhinogrundPilgrimsRestLocation : EnemyItemDropLocation
{
    protected override void DoLoad()
    {
        base.DoLoad();
        Using(new SceneEditGroup { { SceneName!, ModifyScene } });
        Using(new FsmEditGroup { { new(SceneName!, "Rhino Gate Notify", "Control"), SuppressEscape } });
    }

    private void ModifyScene(Scene scene)
    {
        // Prevent the rhino from falling out the door.
        GameObject blocker = scene.NewGameObject();
        blocker.name = $"{Name}-Blocker";
        blocker.transform.position = new(128.5f, 12);
        blocker.layer = (int)PhysLayers.TERRAIN;
        BoxCollider2D box = blocker.AddComponent<BoxCollider2D>();
        box.size = new(2, 6);
        box.isTrigger = false;
        Physics2D.IgnoreCollision(box, HeroController.instance.GetComponent<Collider2D>());

        // Force the rhino to be alive.
        GameObject rhino = scene.FindGameObject("Rhino Scene/Rhino")!;
        HelperExtensions.RemoveComponents<DeactivateIfPlayerdataTrue>(rhino);
        rhino.SetActive(true);
        // Stop ramming if the gate is open.
        rhino.AddComponent<UpdateRamming>();
    }

    // Don't signal the rhino to escape.
    private void SuppressEscape(PlayMakerFSM fsm) => fsm.MustGetState("Send").Actions = [];
}

file class UpdateRamming : MonoBehaviour
{
    private FsmBool? ramming;

    private void Awake() => ramming = gameObject.LocateMyFSM("Control").FsmVariables.GetFsmBool("Ramming");

    private void Update()
    {
        if (!PlayerDataAccess.rhinoChurchUnlocked) return;

        ramming?.Value = true;
        Destroy(this);
    }
}
