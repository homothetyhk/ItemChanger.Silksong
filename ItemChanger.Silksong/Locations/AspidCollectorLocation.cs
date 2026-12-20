using ItemChanger.Extensions;
using ItemChanger.Items;
using ItemChanger.Locations;
using ItemChanger.Silksong.Assets;
using ItemChanger.Silksong.Components;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Extensions;
using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.Tags;
using Silksong.FsmUtil;
using Silksong.FsmUtil.Actions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// Location where an Aspid enemy holds an item.
/// </summary>
public class AspidCollectorLocation : ContainerLocation
{
    public required string ObjectName { get; init; }

    public AspidCollectorLocation()
    {
        // TODO: Instead of spawning a flea container, this (and other containers) should spawn a Flea Rescue object directly.
        if (!HasTag<FleaControlTag>())
            AddTag(new FleaControlTag { Info = new() { AllowedTypes = [FleaContainerType.Scared] } });
    }

    protected override void DoLoad() => Using(new SceneEditGroup() { { SceneName!, ModifyScene } });

    protected override void DoUnload() { }

    private static readonly Vector3 MOUTH_OFFSET = new(-0.36f, -0.9f);

    private void ModifyScene(Scene scene)
    {
        GameObject? aspid = scene.FindGameObject(ObjectName);
        if (aspid == null)
            throw new ArgumentException($"Could not find '{ObjectName}' in '{SceneName}'");

        // Remove any preview objects.
        string[] objectNames = ["Berry Sprite", "Fake Pickup", "Flea", "Flea Rescue", "Mossberry Pickup"];
        foreach (string name in objectNames)
        {
            GameObject? child = aspid.FindChild(name);
            if (child != null)
                UObject.Destroy(child);
        }

        bool empty = Placement!.AllObtained();

        // If the aspid is contingent on its contents, preserve that property.
        if (aspid.TryGetComponent<DeactivateIfPlayerdataTrue>(out var component))
        {
            UObject.Destroy(component);
            aspid.SetActive(true);
            if (empty)
            {
                aspid.AddComponent<Deactivator>();
                return;
            }
        }

        // Clean up the FSMs.
        PlayMakerFSM controller = aspid.LocateMyFSM("Control");
        controller.FsmVariables.GetFsmBool("Flea Carrier").Value = !empty;
        UObject.Destroy(aspid.LocateMyFSM("Sync Berry Sprite"));

        if (!empty)
        {
            // Choose a preview prefab.
            // TODO: This could probably be shared with other locations/containers, such as BreakableWithDummyLocation.
            // TODO: This should support more unique previews for e.g. other shiny colors, mask shards, spool fragments, etc.
            List<Item> items = [.. Placement.Items.Where(i => !i.IsObtained())];
            if (items.Any(i => i is FleaItem))
            {
                GameObject flea = GameObjectKeys.ASPID_FLEA_FAKE().InstantiateAsset(scene);
                flea.transform.SetParent(aspid.transform, worldPositionStays: true);
                flea.transform.SetLocalPositionAndRotation(new(-0.53f, -1.64f, -0.0011f), Quaternion.Euler(0, 0, 85.6783f));
                flea.SetActive(true);
            }
            else if (items.Any(i => i.Name == ItemNames.Mossberry))
            {
                GameObject shiny = GameObjectKeys.ASPID_MOSSBERRY_FAKE_PICKUP().InstantiateAsset(scene);
                shiny.transform.SetParent(aspid.transform, worldPositionStays: true);
                shiny.transform.localPosition = MOUTH_OFFSET;
                shiny.transform.localScale = new(1.35f, 1.35f, 1.35f);
                shiny.SetActive(true);
                GameObject berry = GameObjectKeys.ASPID_MOSSBERRY_SPRITE().InstantiateAsset(scene);
                berry.transform.SetParent(aspid.transform, worldPositionStays: true);
                berry.SetActive(true);
            }
            else
            {
                GameObject shiny = GameObjectKeys.FAKE_SHINY().InstantiateAsset(scene);
                shiny.transform.SetParent(aspid.transform, worldPositionStays: true);
                shiny.transform.localPosition = MOUTH_OFFSET;
                shiny.transform.SetPositionZ(0.0229f);
                shiny.transform.localScale = new(2f, 2f, 2f);
                shiny.SetActive(true);
            }
        }

        // Fling items from mouth.
        GameObject mouth = scene.NewGameObject();
        mouth.transform.SetParent(aspid.transform, worldPositionStays: true);
        mouth.transform.localPosition = MOUTH_OFFSET;
        mouth.transform.localScale = Vector3.one;

        controller.MustGetState("Die").Actions = [new LambdaAction() { Method = () => SpawnItems(mouth) }];
    }

    private void SpawnItems(GameObject mouth)
    {
        mouth.transform.SetParent(null);

        GetContainer(mouth.scene, out var container, out var info);
        if (!DelayedShinyLocation.MaybeFlingItems(mouth.transform.position, container, info))
            this.ReplaceContainer(container, info, mouth);
    }
}
