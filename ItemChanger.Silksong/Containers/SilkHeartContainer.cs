using Benchwarp.Data;
using GlobalEnums;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Containers;
using ItemChanger.Enums;
using ItemChanger.Extensions;
using ItemChanger.Items;
using ItemChanger.Silksong.Assets;
using ItemChanger.Silksong.Components;
using ItemChanger.Silksong.Extensions;
using ItemChanger.Silksong.Items;
using Silksong.FsmUtil;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityHelpers = Silksong.UnityHelper.Extensions.UnityExtensions;

namespace ItemChanger.Silksong.Containers;

public class SilkHeartContainer : Container
{
    public const float HastenFactor = 1.8f;

    public class SilkHeartControlInfo
    {
        public class FloatAndDropParams
        {
            /// <summary>
            /// Creates float-and-drop parameters for a chest.
            /// </summary>
            public static FloatAndDropParams FromFling() => new()
            {
                FloatHeight = 8f,
                DropHeight = 3.5f
            };

            /// <summary>
            /// Hover a fixed distance from the ground.
            /// </summary>
            public static FloatAndDropParams FromShiny() => new()
            {
                FloatHeight = 2.5f,
                DropHeight = 2.5f
            };

            /// <summary>
            /// Gets the buffer distance maintained below a ceiling.
            /// </summary>
            public float CeilingBuffer { get; init; } = 2f;
            /// <summary>
            /// Height to float to after spawning.
            /// </summary>
            public required float FloatHeight { get; init; }
            /// <summary>
            /// Height to drop to after delay.
            /// </summary>
            public required float DropHeight { get; init; }
        }

        /// <summary>
        /// Parameters for floating upwards, then dropping after a delay once spawned.
        /// </summary>
        public FloatAndDropParams FloatAndDrop { get; init; } = FloatAndDropParams.FromShiny();

        /// <summary>
        /// If true, make a screen flash when this item appears.
        /// </summary>
        public bool FlashOnSpawn { get; init; } = false;

        /// <summary>
        /// Gets or initializes the scene associated with the memory.
        /// </summary>
        public string WarpSceneName { get; init; } = "";

        /// <summary>
        /// If true, set the requisite PDBool when Hornet receives the items.
        /// </summary>
        public string PlayerDataBoolName { get; init; } = "";
    }

    public static SilkHeartContainer Instance { get; } = new();

    [method: SetsRequiredMembers]
    public class SilkHeartContainerInfo(ContainerInfo containerInfo, SilkHeartControlInfo silkHeartInfo) : ExtendedContainerInfo<SilkHeartControlInfo>(containerInfo, silkHeartInfo) { }

    public override string Name => ContainerNames.SilkHeart;

    public override uint SupportedCapabilities => SilksongCapabilities.ChangeScene;

    public override bool SupportsInstantiate => true;

    public override bool SupportsModifyInPlace => true;

    public override GameObject GetNewContainer(ContainerInfo info)
    {
        SilkHeartControlInfo controlInfo = info.GetExtendedContainerInfo<SilkHeartControlInfo>();

        GameObject obj = GameObjectKeys.SILK_HEART().InstantiateAsset(info.ContainingScene);
        PlayMakerFSM fsm = obj.LocateMyFSM("Control");
        FsmState init = fsm.MustGetState("Init");
        foreach (SetMeshRenderer action in init.GetActionsOfType<SetMeshRenderer>())
            action.enabled = false;
        init.AddMethod(_ => InitializeSilkHeart(obj, controlInfo));

        // Skip the spawning animation, make the Silk Heart appear immediately.
        init.ChangeTransition("FINISHED", "Form Effects");

        // Perform modifications.
        ModifyContainerInPlace(obj, info);

        fsm.MustGetState("Form Effects").InsertAction(0, new SilkHeartRiseAction(obj, controlInfo.FloatAndDrop));
        obj.SetActive(true);
        return obj;
    }

    private static void InitializeSilkHeart(GameObject obj, SilkHeartControlInfo controlInfo)
    {
        GameObject shell = obj.FindChild("Shell")!;
        UnityHelpers.RemoveComponents<DeactivateAfter2dtkAnimation>(shell);
        shell.GetComponent<tk2dSprite>().color = Color.white;
        shell.SetActive(true);
        shell.GetComponent<tk2dSpriteAnimator>().Play("Shell Appear");

        GameObject heart = obj.FindChild("Heart")!;
        heart.SetActive(true);
        heart.GetComponent<tk2dSpriteAnimator>().Play("Heart Appear");

        obj.FindChild("Audio Loop Heartbeat")!.GetComponent<AudioSource>().Play();
        obj.FindChild("Form Effects")!.SetActive(true);
        obj.FindChild("Idle Glow")!.SetActive(true);
        obj.FindChild("Start Glow")!.SetActive(controlInfo.FlashOnSpawn);
    }

    private static readonly IReadOnlyCollection<string> NoHasten = new HashSet<string>(["Fall Down", "Bob Up", "Bob Up N", "Bob Down", "Bob Down N"]);

    public override void ModifyContainerInPlace(GameObject obj, ContainerInfo info)
    {
        info.ApplyTo(obj);

        SilkHeartControlInfo controlInfo = info.GetExtendedContainerInfo<SilkHeartControlInfo>();
        PlayMakerFSM fsm = obj.LocateMyFSM("Control");
        fsm.FsmVariables.GetFsmBool("Stay Kneeling").Value = false;

        bool doSceneTransition = false;
        if (controlInfo.WarpSceneName != "")
        {
            doSceneTransition = true;
            fsm.FsmVariables.GetFsmString("Memory Scene").Value = controlInfo.WarpSceneName;

            FsmState icGiveItems = fsm.AddState("IC Give Items");
            icGiveItems.AddLambdaMethod(GiveItems);
            icGiveItems.AddTransition("FINISHED", "Memory Scene");

            FsmState fadeAudioDown = fsm.MustGetState("Fade Audio Down");
            fadeAudioDown.ChangeTransition("FINISHED", "IC Give Items");

            fsm.MustGetState("Memory Scene").GetFirstActionOfType<BeginSceneTransition>()!.entryGateName = PrimitiveGateNames.door_cinematicEnd;
        }
        else
            fsm.FsmVariables.GetFsmString("Memory Scene").Value = "";

        // When returning, skip silk heart checks.
        fsm.MustGetState("Regen Last Silk").InsertMethod(0, _ => fsm.SendEvent("CANCEL"));

        // Hasten.
        foreach (FsmState state in obj.LocateMyFSM("Control").Fsm.States)
        {
            if (NoHasten.Contains(state.Name))
                continue;

            state.Hasten(HastenFactor);
        }
        // This wait is controlled by a variable so we have to manage it manually.
        FsmState upPause = fsm.MustGetState("Up Pause");
        upPause.InsertMethod(0, _ => upPause.GetFirstActionOfType<Wait>()!.time = fsm.FsmVariables.GetFsmFloat("Up Pause").Value / HastenFactor);

        FsmState formEffects = fsm.MustGetState("Form Effects");

        // If there are no silk hearts and no scene transition, fling the items directly.
        if (!doSceneTransition && !info.GiveInfo.Items.Any(item => !item.IsObtained() && item is SilkHeartItem))
        {
            // Remove all transitions to the "Take Control" state.
            foreach (FsmState state in fsm.Fsm.States)
                state.RemoveTransition("TOUCH");

            // Once appeared, immediately shatter into items.
            formEffects.ChangeTransition("FINISHED", "Shatter");

            // After the shatter is complete, destroy the object.
            FsmState afterShatter = fsm.AddState("After Shatter");
            afterShatter.AddMethod(_ => UObject.Destroy(obj));

            FsmState shatter = fsm.MustGetState("Shatter");
            shatter.InsertMethod(0, _ =>
            {
                // Fling items out freely.
                GameObject surrogate = obj.scene.NewGameObject();
                surrogate.transform.position = obj.transform.position;
                info.OpenAndFlingItems(surrogate.transform, ContainerNames.Chest);
            });
            shatter.ChangeTransition("FINISHED", "After Shatter");
        }
        else  // Otherwise, go throught he normal FSM flow.
        {
            FsmState setData = fsm.MustGetState("Set Data");
            setData.Actions = [];
            setData.AddLambdaMethod(GiveItems);
        }

        // Make hornet invulnerable once we take control.
        fsm.MustGetState("Take Control").InsertMethod(0, _ => obj.AddComponent<HornetTemporaryInvuln>());
        fsm.MustGetState("Collected").AddMethod(_ => UObject.Destroy(obj));

        void GiveItems(Action callback)
        {
            if (controlInfo.PlayerDataBoolName != "")
                PlayerData.instance.SetBool(controlInfo.PlayerDataBoolName, true);

            GiveInfo giveInfo = new()
            {
                Container = Name,
                FlingType = FlingType.DirectDeposit,
                MessageType = MessageType.Any,
                Transform = obj.transform,
            };
            info.GiveInfo.Placement.GiveSome(info.GiveInfo.Items, giveInfo, callback);
        }
    }

    protected override void DoLoad() { }

    protected override void DoUnload() { }
}

/// <summary>
/// Raises an object from its starting position and tracks the ground position for its drop.
/// </summary>The object to rise.The parameters that determine the rise and drop positions.
file class SilkHeartRiseAction(
    GameObject obj, SilkHeartContainer.SilkHeartControlInfo.FloatAndDropParams floatAndDrop) : FsmStateAction
{
    private const float RaycastDistance = 256;
    private const int TerrainMask = 1 << (int)PhysLayers.TERRAIN;
    private const float Duration = 0.5f;

    private Vector3 startPos;
    private Vector3 floatPos;
    private Vector3 dropPos;
    private float elapsed;

    public override void OnEnter()
    {
        startPos = obj.transform.position;

        RaycastHit2D ground = Physics2D.Raycast(startPos, Vector2.down, RaycastDistance, TerrainMask);
        float groundY = ground.collider != null ? ground.point.y : startPos.y;
        RaycastHit2D ceiling = Physics2D.Raycast(startPos, Vector2.up, RaycastDistance, TerrainMask);
        float ceilingY = ceiling.collider != null ? ceiling.point.y : startPos.y + RaycastDistance;

        float floatY;
        float dropY;
        if (ceilingY - groundY <= floatAndDrop.CeilingBuffer + floatAndDrop.DropHeight)
        {
            // The space is too narrow; go to the middle.
            floatY = dropY = (ceilingY + groundY) / 2;
        }
        else
        {
            floatY = Mathf.Min(groundY + floatAndDrop.FloatHeight, ceilingY - floatAndDrop.CeilingBuffer);
            dropY = groundY + floatAndDrop.DropHeight;
        }

        floatPos = startPos with { y = floatY };
        dropPos = startPos with { y = dropY };
        elapsed = 0f;
    }

    public override void OnUpdate()
    {
        elapsed += Time.deltaTime;
        if (elapsed >= Duration)
        {
            obj.transform.position = floatPos;
            Fsm.FsmComponent.SendEvent("FINISHED");
        }
        else
        {
            float progress = Mathf.Sin(elapsed / Duration * Mathf.PI / 2);
            obj.transform.position = Vector3.LerpUnclamped(startPos, floatPos, progress);
        }
    }

    public override void OnExit() => obj.FindChild("Ground Point")!.transform.position = dropPos;
}
