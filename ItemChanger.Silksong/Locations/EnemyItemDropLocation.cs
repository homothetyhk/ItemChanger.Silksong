using HarmonyLib;
using ItemChanger.Extensions;
using ItemChanger.Locations;
using ItemChanger.Silksong.Extensions;
using ItemChanger.Silksong.Util;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Locations;

public class EnemyItemDropLocation : ContainerLocation
{
    public required string EnemyObjectName { get; init; }

    private static readonly RefCountedDisposable patches = new(() => new HarmonyPatchGroup { typeof(Patches) });

    protected override void DoLoad()
    {
        Using(patches.Ref());
        Using(new SceneEditGroup { { SceneName!, ModifyScene } });
    }

    protected override void DoUnload() { }

    // Since the HealthManager's game object is destroyed when SpawnItemDrop is called, the traditional approach of using a marker component doesn't work here.
    private static readonly ConditionalWeakTable<HealthManager, DropScene> modifiedEnemies = [];

    private void ModifyScene(Scene scene)
    {
        var health = scene.FindGameObject(EnemyObjectName)!.GetComponent<HealthManager>();
        modifiedEnemies.Add(health, new(scene, this));
    }

    [HarmonyPatch]
    private static class Patches
    {
        [HarmonyPatch(typeof(HealthManager), nameof(HealthManager.SpawnItemDrop))]
        [HarmonyPrefix]
        private static bool SpawnItemDrop(HealthManager __instance, SavedItem dropItem, int count, CollectableItemPickup prefab, Transform spawnPoint, int limit)
        {
            if (!modifiedEnemies.TryGetValue(__instance, out DropScene dropScene))
                return true;

            (Scene scene, EnemyItemDropLocation location) = dropScene;
            location.GetContainer(scene, out var container, out var info);
            if (!DelayedShinyLocation.MaybeFlingItems(spawnPoint.position, container, info))
            {
                GameObject target = scene.NewGameObject();
                target.transform.position = spawnPoint.position;
                location.ReplaceContainer(container, info, target);
            }

            return false;
        }
    }

    private record DropScene(Scene Scene, EnemyItemDropLocation Location) { }
}
