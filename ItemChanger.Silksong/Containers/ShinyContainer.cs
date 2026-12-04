using GlobalSettings;
using ItemChanger.Containers;
using ItemChanger.Extensions;
using ItemChanger.Items;
using ItemChanger.Placements;
using ItemChanger.Silksong.Components;
using ItemChanger.Silksong.Extensions;
using ItemChanger.Silksong.Modules.YNBox;
using ItemChanger.Silksong.Tags;
using Silksong.UnityHelper.Extensions;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityHelpers = Silksong.UnityHelper.Extensions.UnityExtensions;

namespace ItemChanger.Silksong.Containers;

/// <summary>
/// The default Silksong container, modeling a collectable shiny item.
/// </summary>
public class ShinyContainer : Container
{
    public enum ShinyType
    {
        /// <summary>
        /// Regular shinies which require an interact animation to pick up.
        /// </summary>
        Normal,
        /// <summary>
        /// Shinies which are obtained on contact.
        /// </summary>
        Instant,
    }

    [Flags]
    public enum ShinyControlFlags
    {
        /// <summary>
        /// The feather effect as applied to Crawbug feather shinies.
        /// </summary>
        AddFeatherEffect = 1 << 0,
        /// <summary>
        /// Removes BreakOnHazard component, allowing shiny to remain active after touching a hazard.
        /// </summary>
        AllowHazardFloat = 1 << 1,

        Default = 0,
    }

    [Flags]
    public enum RemoveShinyEventFlags
    {
        /// <summary>
        /// Indicates that the item was picked up.
        /// </summary>
        OnPickedUp = 1 << 0,
        /// <summary>
        /// Clear the 'OnPickup' UnityEvent on the pickup.
        /// </summary>
        OnPickup = 1 << 1,
        /// <summary>
        /// Clear the 'OnPickupEnd' UnityEvent on the pickup.
        /// </summary>
        OnPickupEnd = 1 << 2,
        /// <summary>
        /// Clear the 'OnPreviouslyPickedUp' UnityEvent on the pickup.
        /// </summary>
        OnPreviouslyPickedUp = 1 << 3,
        /// <summary>
        /// Clear all UnityEvents on the pickup.
        /// </summary>
        All = 0xfffffff,
        /// <summary>
        /// Don't modify the UnityEvents on the pickup.
        /// </summary>
        Default = 0,
    }

    public enum ShinyFling
    {
        /// <summary>
        /// The shiny's fling is not modified. Existing shinies will keep their existing fling.
        /// New shinies have no fling, but fall under the gravity of their rigidbodies (essentially equivalent to Drop).
        /// </summary>
        KeepExisting,
        /// <summary>
        /// The shiny has no Rigidbody and should not be given one.
        /// Its physics are controlled through a parent object or some other mechanism.
        /// </summary>
        KeepExistingNoRigidbody,
        /// <summary>
        /// Flings shiny with speed 0, leaving it to fall under its rigidbody's gravity.
        /// </summary>
        Drop,
        /// <summary>
        /// Flings shiny left or right with equal probability.
        /// </summary>
        Random,
        /// <summary>
        /// Flings shiny at speed 22f and angle 100f.
        /// </summary>
        Left,
        /// <summary>
        /// Flings shiny at speed 22f and angle 80f.
        /// </summary>
        Right,
        /// <summary>
        /// Flings shiny left or right depending on hero position.
        /// </summary>
        AwayFromHero,
        /// <summary>
        /// Does not fling shiny, sets rigidbody as kinematic so that shiny does not fall under gravity.
        /// </summary>
        FloatInPlace,
    }
    
    public record ShinyControlInfo
    {
        public ShinyType ShinyType { get; init; } = ShinyType.Normal;
        public ShinyControlFlags ShinyControlFlags { get; init; } = ShinyControlFlags.Default;
        public RemoveShinyEventFlags RemoveShinyEventFlags { get; init; } = RemoveShinyEventFlags.Default;
        public ShinyFling ShinyFling { get; init; } = ShinyFling.KeepExisting;
    }

    [method: SetsRequiredMembers]
    public class ShinyContainerInfo(ContainerInfo containerInfo, ShinyControlInfo shinyInfo) : ExtendedContainerInfo<ShinyControlInfo>(containerInfo, shinyInfo) { }

    public static ShinyContainer Instance { get; } = new();

    public override string Name => ContainerNames.Shiny;

    public override uint SupportedCapabilities => ContainerCapabilities.PayCosts | SilksongCapabilities.ChangeScene;

    public override bool SupportsInstantiate => true;

    public override bool SupportsModifyInPlace => true;

    public override GameObject GetNewContainer(ContainerInfo info)
    {
        ShinyControlInfo shinyInfo = info.GetExtendedContainerInfo<ShinyControlInfo>();
 
        bool isInstant = shinyInfo?.ShinyType == ShinyType.Instant;
        CollectableItemPickup prefabComponent = isInstant ? Gameplay.CollectableItemPickupInstantPrefab : Gameplay.CollectableItemPickupPrefab;

        GameObject shiny = info.ContainingScene.Instantiate(prefabComponent.gameObject);
        shiny.name = info.GetGameObjectName("IC Shiny Item");
        ModifyContainerInPlace(shiny, info);
        return shiny;
    }

    public override void ModifyContainerInPlace(GameObject obj, ContainerInfo info)
    {
        info.ApplyTo(obj);

        CollectableItemPickup shiny = obj.GetComponent<CollectableItemPickup>();
        SavedContainerItem item = ScriptableObject.CreateInstance<SavedContainerItem>();
        item.ContainerInfo = info;
        item.ContainerTransform = shiny.transform;

        if (obj.GetComponent<CollectableItemPickup>().pickupTrigger != null)
        {
            // Only support small message type for instant shiny
            item.SupportedMessageTypes = Enums.MessageType.SmallPopup;
        }
        else
        {
            item.SupportedMessageTypes = Enums.MessageType.Any;
            item.RetainControl = true;
        }
        shiny.SetItem(item);

        ShinyControlInfo shinyInfo = info.GetExtendedContainerInfo<ShinyControlInfo>();
        ShinyControlFlags controlFlags = shinyInfo.ShinyControlFlags;

        if (controlFlags.HasFlag(ShinyControlFlags.AddFeatherEffect))
        {
            AddFeatherEffect(obj);
        }
        if (controlFlags.HasFlag(ShinyControlFlags.AllowHazardFloat))
        {
            AllowHazardFloat(obj);
        }

        RemoveShinyEventFlags removeFlags = shinyInfo.RemoveShinyEventFlags;
        if (removeFlags.HasFlag(RemoveShinyEventFlags.OnPickedUp))
            shiny.OnPickedUp.RemovePersistentListeners();
        if (removeFlags.HasFlag(RemoveShinyEventFlags.OnPickup))
            shiny.OnPickup.RemovePersistentListeners();
        if (removeFlags.HasFlag(RemoveShinyEventFlags.OnPickupEnd))
            shiny.OnPickupEnd.RemovePersistentListeners();
        if (removeFlags.HasFlag(RemoveShinyEventFlags.OnPreviouslyPickedUp))
            shiny.OnPreviouslyPickedUp.RemovePersistentListeners();

        ShinyFling fling = shinyInfo.ShinyFling;
        if (fling != ShinyFling.KeepExistingNoRigidbody)
        {
            Rigidbody2D rb = shiny.gameObject.GetOrAddComponent<Rigidbody2D>();

            if (fling == ShinyFling.KeepExisting)
            {
                // no-op
            }
            else if (fling == ShinyFling.FloatInPlace)
            {
                shiny.fling = false;
                rb.bodyType = RigidbodyType2D.Kinematic;
                shiny.pickupAnim = CollectableItemPickup.PickupAnimations.Stand;
                // FloatInPlace shinies are already static — the prefab's waitForStoppedMoving
                // behavior would deactivate interactEvents until the rigidbody settles, but a
                // kinematic body never moves so we force-activate interactEvents immediately.
                shiny.gameObject.GetComponent<InteractEvents>()?.Activate();

            }
            else
            {
                shiny.fling = true;
                rb.bodyType = RigidbodyType2D.Dynamic;
                shiny.pickupAnim = CollectableItemPickup.PickupAnimations.Normal;
                shiny.flingDirection = fling switch
                {
                    ShinyFling.Random => CollectableItemPickup.FlingDirection.Either,
                    ShinyFling.Left => CollectableItemPickup.FlingDirection.Left,
                    ShinyFling.Right => CollectableItemPickup.FlingDirection.Right,
                    ShinyFling.AwayFromHero => CollectableItemPickup.FlingDirection.AwayFromHero,
                    ShinyFling.Drop or _ => CollectableItemPickup.FlingDirection.Drop,
                };
            }
        }

        Placement placement = info.GiveInfo.Placement;
        if (placement.GetPlacementAndLocationTags().OfType<IHintBoxTag>().FirstOrDefault() is IHintBoxTag hintTag)
        {
            HintBox box = obj.AddComponent<HintBox>();
            box.Apply(hintTag);
        }

        if (info.CostInfo is not null)
        {
            CustomYNBoxInfo boxInfo = obj.AddComponent<CustomYNBoxInfo>();
            boxInfo.Cost = info.CostInfo.Cost;
            boxInfo.TextGetter = () => info.CostInfo.GetUIName();
        }

        if ((info.RequestedCapabilities & SilksongCapabilities.ChangeScene) != 0)
        {
            try
            {
                ChangeSceneTag changeSceneTag = info.GiveInfo.Placement.GetPlacementAndLocationTags().OfType<ChangeSceneTag>().Single();
                item.ForceCanGetMore = true;
                shiny.OnPickupEnd.AddListener(() => GameManager.instance.BeginSceneTransition(new()
                {
                    SceneName = changeSceneTag.TargetScene,
                    EntryGateName = changeSceneTag.TargetGate,
                    PreventCameraFadeOut = false,
                    WaitForSceneTransitionCameraFade = true,
                    Visualization = GameManager.SceneLoadVisualizations.Default,
                    AlwaysUnloadUnusedAssets = true,
                    IsFirstLevelForPlayer = false
                }));
            }
            catch (Exception e)
            {
                LogError($"Missing or ambiguous change scene tag on shiny {shiny.name} in {shiny.gameObject.scene.name}:\n{e}");
            }
        }

        bool foundColors = false;
        Color newSpriteColor = Color.white;
        Color newWaveColor = Color.white;
        foreach (Item icItem in info.GiveInfo.Items)
        {
            foreach (ShinyModifierTag tag in icItem.GetTags<ShinyModifierTag>())
            {
                tag.ModifyShinyContainer(placement, icItem, shiny);
                if (!foundColors && tag.GetAlternateColors(out newSpriteColor, out newWaveColor))
                    foundColors = true;
            }
        }

        // Always set colors in order to unset prior modifications.
        shiny.GetComponent<SpriteRenderer>().color = newSpriteColor;
        UnityHelpers.FindChild(obj, "White Wave")!.GetComponent<SpriteRenderer>().color = newWaveColor;
    }

    public static void Spawn(ContainerInfo info, Item item, Transform itemParent, bool fling)
    {
        ShinyContainerInfo shinyInfo = new(
            containerInfo: ContainerInfo.FromPlacementAndItems(
                info.GiveInfo.Placement,
                [item],
                info.ContainingScene,
                ContainerNames.Shiny,
                info.GiveInfo.FlingType
            ),
            shinyInfo: new() { ShinyFling = fling ? ShinyFling.Random : ShinyFling.Drop });

        GameObject shiny = Instance.GetNewContainer(shinyInfo);
        shiny.transform.SetParent(itemParent);
        shiny.transform.position = itemParent.position;
        shiny.SetActive(true);
    }

    /// <summary>
    /// Add the default feather effect as applied to the Crawbug feather shinies.
    /// </summary>
    /// <returns>A <see cref="FeatherPhysics" /> component.</returns>
    public static FeatherPhysics AddFeatherEffect(GameObject go)
    {
        FeatherPhysics feather = go.AddComponent<FeatherPhysics>();
        feather.body = go.GetComponent<Rigidbody2D>();
        feather.transitionTime = 0.3f;
        feather.curveTime = 5f;
        feather.velocityMagnitudeX = 4.0f;
        feather.velocityMagnitudeY = -1.5f;
        feather.doNotAnimateY = false;
        feather.groundRayOrigin = Vector2.zero;
        feather.groundRayLength = 0.2f;

        feather.velocityCurveX = new(
            new Keyframe(0f, 1f, 0f, 0f, 0.3333333f, 0.3333333f),
            new Keyframe(0.2454834f, -0.005889893f, -0.377949f, -0.377949f, 0.3333333f, 0.3333333f),
            new Keyframe(0.5f, -1.00885f, 0f, 0f, 0.3333333f, 0.3333333f),
            new Keyframe(0.75f, 0.01470588f, -0.3526232f, -0.3526232f, 0.3333333f, 0.3333333f),
            new Keyframe(1f, 1f, 0f, 0f, 0.3333333f, 0.3333333f)
        )
        {
            preWrapMode = WrapMode.Loop,
            postWrapMode = WrapMode.Loop,
        };
        feather.velocityCurveY = new(
            new Keyframe(0f, 1f, 0f, 0f, 0.3333333f, 0.3333333f),
            new Keyframe(0.2501446f, 1.311527f, 0f, 0f, 0.3333333f, 0.3333333f),
            new Keyframe(0.7323256f, 0.6387825f, -0.002980232f, -0.002980232f, 0.3333333f, 0.3333333f),
            new Keyframe(1f, 1f, 0f, 0f, 0.3333333f, 0.3333333f)
        )
        {
            preWrapMode = WrapMode.ClampForever,
            postWrapMode = WrapMode.ClampForever,
        };

        return feather;
    }

    public static void AllowHazardFloat(GameObject go)
    {
        UObject.Destroy(go.GetComponent<BreakOnHazard>());
    }

    protected override void DoLoad()
    {
    }

    protected override void DoUnload()
    {
    }

}
