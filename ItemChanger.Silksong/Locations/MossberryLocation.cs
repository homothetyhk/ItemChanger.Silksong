using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Extensions;
using ItemChanger.Locations;
using ItemChanger.Silksong.Components;
using ItemChanger.Silksong.Extensions;
using Silksong.FsmUtil;
using Silksong.FsmUtil.Actions;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Represents a container location associated with mossberries.
/// </summary>
public class MossberryLocation : ContainerLocation
{
    public required string ObjectName { get; init; }

    protected override void DoLoad() => Using(new SceneEditGroup() { { SceneName!, ModifyScene } });

    protected override void DoUnload() { }

    private void ModifyScene(Scene scene)
    {
        GameObject? obj = scene.FindGameObject(ObjectName);
        if (obj == null)
            throw new ArgumentException($"Could not find '{ObjectName}' in '{scene.name}'");

        if (Placement!.AllObtained())
        {
            obj.AddComponent<Deactivator>();
            return;
        }

        UObject.Destroy(obj.GetComponent<PersistentBoolItem>());
        PlayMakerFSM control = obj.LocateMyFSM("Control");

        // Don't spawn the mossberry; we'll spawn our own items on break.
        control.MustGetState("Init").GetFirstActionOfType<CreateObject>()?.enabled = false;

        FsmState breakState = control.MustGetState("Break");
        ActivateGameObject action = breakState.Actions.OfType<ActivateGameObject>().FirstOrDefault(a => a.activate.Value);
        breakState.ReplaceAction(new LambdaAction() { Method = () => SpawnItems(obj) }, breakState.Actions.IndexOf(action));
    }

    private void SpawnItems(GameObject src)
    {
        GetContainer(src.scene, out var container, out var info);
        if (!DelayedShinyLocation.MaybeFlingItems(src.transform.position, container, info))
            this.ReplaceContainer(container, info, src);
    }
}
