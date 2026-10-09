using HarmonyLib;
using ItemChanger.Containers;
using ItemChanger.Costs;
using ItemChanger.Extensions;
using ItemChanger.Items;
using ItemChanger.Locations;
using ItemChanger.Placements;
using ItemChanger.Silksong.Assets;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.Modules;
using ItemChanger.Silksong.Util;
using ItemChanger.Tags;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Locations;

/// <summary>
/// An ant string, typically found in Hunter's March or Far Fields.
/// </summary>
public class AntStringLocation : ContainerLocation
{
    private enum PresentationType
    {
        Rosaries,
        ShellShards,
        Item
    }

    /// <summary>
    /// The BreakableHolder object representing the ant string.
    /// </summary>
    public required string ObjectName { get; init; }

    private static readonly RefCountedDisposable patch = new(() => new HarmonyPatchGroup { typeof(Patches) });

    protected override void DoLoad()
    {
        Using(new SceneEditGroup { { SceneName!, ModifyScene } });
        Using(patch.Ref());
    }

    protected override void DoUnload() { }

    private static readonly int BreakHash = Animator.StringToHash("Break");

    private static GameObject DummyHolderPrefab => GameObjectKeys.ANT_ITEM_STRING().GetPrefab().FindChild("Dummy Parent")!;

    private ShinyObjects CreateShinyObjects(GameObject antString, IEnumerable<Item> items, Vector3 localPosition, Cost? cost = null)
    {
        GameObject itemHolder = antString.scene.NewGameObject();
        itemHolder.name = $"IC-{Name}-ItemHolder";
        itemHolder.transform.SetParent(antString.transform, worldPositionStays: true);
        itemHolder.transform.localPosition = localPosition;
        itemHolder.SetActive(false);

        ContainerInfo info = ContainerInfo.FromPlacementAndItems(Placement!, items, antString.scene, ContainerNames.Shiny, Enums.FlingType.Everywhere, cost);
        GameObject itemObject = ShinyContainer.Instance.GetNewContainer(info);
        itemObject.transform.SetParent(itemHolder.transform, worldPositionStays: true);
        itemObject.transform.localPosition = Vector3.zero;
        itemObject.SetActive(true);

        GameObject dummyHolder = UObject.Instantiate(DummyHolderPrefab, antString.transform);
        dummyHolder.transform.localPosition = localPosition;
        dummyHolder.SetActive(true);

        return new()
        {
            ContainerInfo = info,
            DummyHolder = dummyHolder,
            ItemHolder = itemHolder,
            ItemObject = itemObject
        };
    }

    private void ModifyScene(Scene scene)
    {
        GameObject? obj = scene.FindGameObject(ObjectName);
        if (obj == null)
            throw new ArgumentException($"Could not find object '{ObjectName}' in scene '{SceneName}'.");

        PresentationType presentationType = ChoosePresentationType(out AssetCache.GameObjectKey template);

        // Display a string of the appropriate type.
        Animator animator = obj.GetComponent<Animator>()!;
        animator.runtimeAnimatorController = template.GetPrefab().GetComponent<Animator>().runtimeAnimatorController;

        // Set the collider to match.
        BoxCollider2D box = obj.GetComponent<BoxCollider2D>();
        BoxCollider2D origBox = template.GetPrefab().GetComponent<BoxCollider2D>();
        box.size = origBox.size;
        box.offset = origBox.offset;

        // Configure the breakable.
        BreakableHolder breakableHolder = obj.GetComponent<BreakableHolder>();
        breakableHolder.payoutPerHit = 1;
        breakableHolder.finalPayout = 1;

        // We will Break the breakable ourselves.
        int totalHits = Placement!.Items.Count;
        breakableHolder.hitsLeft = totalHits + 1;
        breakableHolder.totalHits = totalHits + 1;

        // Remove child shinies, if present.
        List<Transform> children = [.. obj.transform.OfType<Transform>()];
        foreach (Transform child in children)
            UObject.Destroy(child.gameObject);

        if (!Placement.Items.Any(item => !item.IsObtained()))
        {
            breakableHolder.SetBroken();
            animator.SetTrigger(BreakHash);
            return;  // Nothing left to do.
        }

        AntStringFlinger flinger = obj.AddComponent<AntStringFlinger>();
        flinger.Placement = Placement;

        // Add child shinies.
        if (HasTag<CostTag>())
            flinger.CostShiny = CreateShinyObjects(obj, [.. Placement.Items!.Where(i => !i.IsObtained())], Vector3.zero, GetTag<CostTag>()!.Cost);
        else
        {
            int numShinies = Placement!.Items.Count(item => !MatchesPresentationType(item, presentationType));
            List<float> shinyOffsets = GetShinyOffsets(numShinies);
            ActiveProfile?.Modules.Get<ConsistentRandomnessModule>()?.Shuffle(Name, shinyOffsets);

            List<Item> presentationItems = [];
            SortedDictionary<int, ShinyObjects> shinies = [];
            for (int i = 0; i < Placement.Items.Count; i++)
            {
                Item item = Placement.Items[i];
                if (item.IsObtained())
                    continue;
                else if (MatchesPresentationType(item, presentationType))
                    presentationItems.Add(item);
                else
                    shinies[i] = CreateShinyObjects(obj, [item], new(0, shinyOffsets[i]));
            }
            flinger.PresentationItems = presentationItems;
            flinger.Shinies = shinies;
        }
    }

    private static readonly IReadOnlyList<(int amount, AssetCache.GameObjectKey key)> RosaryPrefabs = [
        (8, GameObjectKeys.ANT_ROSARY_STRING_8()),
        (10, GameObjectKeys.ANT_ROSARY_STRING_10()),
        (40, GameObjectKeys.ANT_ROSARY_STRING_40()),
        (105, GameObjectKeys.ANT_ROSARY_STRING_105())
    ];

    private PresentationType ChoosePresentationType(out AssetCache.GameObjectKey template)
    {
        if (!Placement!.Items.Any(i => !i.IsObtained()) || HasTag<CostTag>())
        {
            template = GameObjectKeys.ANT_ITEM_STRING();
            return PresentationType.Item;
        }

        int rosaries = 0;
        int shellShards = 0;
        foreach (Item item in Placement!.Items.Where(i => !i.IsObtained()))
        {
            switch (item)
            {
                case RosariesItem r:
                    rosaries += r.Amount;
                    break;
                case ShellShardsItem s:
                    shellShards += s.Amount;
                    break;
            }
        }

        if (rosaries > 0)
        {
            if (rosaries < RosaryPrefabs[0].amount)
                template = RosaryPrefabs[0].key;
            else
                template = RosaryPrefabs.Last(p => p.amount <= rosaries).key;
            return PresentationType.Rosaries;
        }
        else if (shellShards > 0)
        {
            template = GameObjectKeys.ANT_SHELL_SHARD_STRING_11();
            return PresentationType.ShellShards;
        }
        else
        {
            template = GameObjectKeys.ANT_ITEM_STRING();
            return PresentationType.Item;
        }
    }

    private static bool MatchesPresentationType(Item item, PresentationType presentationType) => presentationType switch
    {
        PresentationType.Rosaries => item is RosariesItem,
        PresentationType.ShellShards => item is ShellShardsItem,
        _ => false
    };

    private static List<float> GetShinyOffsets(int count)
    {
        float span = Math.Max(0, Math.Min(3f, (count - 1) * 1.25f));
        float gap = span / (count > 2 ? count - 2 : 1);

        // Evenly distribute from the center of the string.
        List<float> ret = [];
        for (int i = 0; i < count; i++)
            ret.Add(i * gap - span / 2);
        return ret;
    }

    private class ShinyObjects
    {
        public required ContainerInfo ContainerInfo;
        public required GameObject DummyHolder;
        public required GameObject ItemHolder;
        public required GameObject ItemObject;

        public void FlingItems()
        {
            DummyHolder.SetActive(false);

            // TODO: Add dynamic fling info when flinging items, to account for needle swings, tools, etc.
            if (DelayedShinyLocation.MaybeFlingItems(ItemObject.transform.position, ShinyContainer.Instance, ContainerInfo))
                UObject.Destroy(ItemHolder);
            else
                ItemHolder.SetActive(true);
        }
    }

    private class AntStringFlinger : MonoBehaviour
    {
        public Placement? Placement;
        public IReadOnlyDictionary<int, ShinyObjects> Shinies = new Dictionary<int, ShinyObjects>();  // Item index => objects
        public IReadOnlyList<Item> PresentationItems = [];
        public ShinyObjects? CostShiny;

        // Fling shinies first, then the presentation item(s).
        private IEnumerable<Action> FlingActions()
        {
            if (CostShiny != null)
            {
                yield return CostShiny.FlingItems;
                yield break;
            }

            foreach (ShinyObjects objs in Shinies?.Values ?? [])
                yield return objs.FlingItems;

            if (PresentationItems.Count > 0)
            {
                GiveInfo giveInfo = new()
                {
                    Container = ContainerNames.Chest,
                    FlingType = Enums.FlingType.Everywhere,
                    Transform = transform,
                    MessageType = Enums.MessageType.SmallPopup
                };

                yield return () =>
                {
                    // Presentation items are guaranteed to have GiveEarly modes.
                    foreach (Item item in PresentationItems)
                        item.Give(Placement!, giveInfo);
                };
            }
        }

        private IEnumerator<Action>? _flingActions;
        private bool _flungAll = false;

        public void FlingNext()
        {
            if (_flungAll)
                return;

            if (_flingActions == null)
            {
                _flingActions = FlingActions().GetEnumerator();
                if (!_flingActions.MoveNext())
                {
                    Break();
                    return;
                }
            }

            _flingActions.Current.Invoke();
            if (!_flingActions.MoveNext())
                Break();
        }

        private void Break()
        {
            gameObject.GetComponent<BreakableHolder>().SetBroken();
            gameObject.GetComponent<Animator>().SetTrigger(BreakHash);
            _flungAll = true;
        }
    }

    [HarmonyPatch]
    private static class Patches
    {
        [HarmonyPatch(typeof(BreakableHolder), nameof(BreakableHolder.FlingHolding))]
        [HarmonyPrefix]
        private static bool FlingHolding(BreakableHolder __instance, ref int amount, ref bool isDirectionRight, ref float flingMultiplier)
        {
            if (!__instance.gameObject.TryGetComponent(out AntStringFlinger flinger))
                return true;

            // Fling the next unobtained item.
            flinger.FlingNext();
            return false;
        }
    }
}