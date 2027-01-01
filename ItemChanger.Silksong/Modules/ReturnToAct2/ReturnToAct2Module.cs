using System.Reflection;
using Benchwarp;
using Benchwarp.Benches;
using Benchwarp.Data;
using Benchwarp.Events;
using GlobalEnums;
using ItemChanger.Events.Args;
using ItemChanger.Extensions;
using ItemChanger.Modules;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.StartDefs;
using MonoDetour.DetourTypes;
using MonoMod.RuntimeDetour;
using Newtonsoft.Json;
using PrepatcherPlugin;
using Silksong.UnityHelper.Extensions;
using UnityEngine;

namespace ItemChanger.Silksong.Modules.ReturnToAct2;

public enum Act2ReturnDestination
{
    Cradle,
    Terminus,
    InteractableLocation,
    OriginalStartDef,
    Custom,
}

/// <summary>
/// Allows returning from Act 3 to Act 2 by snapshotting pre-Act 3 state when
/// <c>GameManager.StartAct3()</c> runs and restoring it from a configurable Weaver tablet.
/// </summary>
[SingletonModule]
public class ReturnToAct2Module : ItemChanger.Modules.Module
{
    public const string DefaultInteractableScene = SceneNames.Song_Enclave;
    public const float DefaultInteractableX = 55.0f;
    public const float DefaultInteractableY = 6.0f;
    public const MapZone DefaultInteractableMapZone = MapZone.CITY_OF_SONG;

    public const string DefaultCradleReturnScene = SceneNames.Cradle_03;
    public const float DefaultCradleReturnX = 2.50f;
    public const float DefaultCradleReturnY = 54.00f;
    public const MapZone DefaultCradleReturnMapZone = MapZone.CRADLE;
    public const string CradleReturnMarkerName = "ITEMCHANGER_RETURN_TO_ACT2_CRADLE_MARKER";

    public string InteractableScene { get; set; } = DefaultInteractableScene;
    public float InteractableX { get; set; } = DefaultInteractableX;
    public float InteractableY { get; set; } = DefaultInteractableY;
    public MapZone InteractableMapZone { get; set; } = DefaultInteractableMapZone;
    public string PromptText { get; set; } = "Return to Act 2?";
    public bool SpawnInteractable { get; set; } = true;
    public bool RevertStartAct3Changes { get; set; } = true;
    public bool RevertBossAndWorldProgress { get; set; } = true;
    public Act2ReturnDestination ReturnDestination { get; set; } = Act2ReturnDestination.Cradle;
    public RespawnInfo? CustomReturnRespawn { get; set; }

    [JsonProperty]
    public Act3StateSnapshot? Snapshot { get; internal set; }

    [JsonIgnore]
    public bool HasSnapshot => Snapshot is not null;

    public event Action? OnReturnedToAct2;

    protected override void DoLoad()
    {
        MethodInfo startAct3 = typeof(GameManager).GetMethod(nameof(GameManager.StartAct3), BindingFlags.NonPublic | BindingFlags.Instance)
            ?? throw new MissingMethodException(typeof(GameManager).FullName, nameof(GameManager.StartAct3));
        // MonoDetour.HookGen does not generate Md.GameManager.StartAct3.
        Using(new Hook(startAct3, OnStartAct3));
        MethodInfo getRespawnInfo = typeof(GameManager).GetMethod(
                nameof(GameManager.GetRespawnInfo),
                BindingFlags.NonPublic | BindingFlags.Instance,
                binder: null,
                types: [typeof(string).MakeByRefType(), typeof(string).MakeByRefType()],
                modifiers: null)
            ?? throw new MissingMethodException(typeof(GameManager).FullName, nameof(GameManager.GetRespawnInfo));
        Using(new Hook(getRespawnInfo, OnGetRespawnInfo));
        Using(Md.BasicNPCBase.OnStartDialogue.ControlFlowPrefix(HandleReturnTabletDialogue));

        Host.GameEvents.OnNextSceneLoaded += OnNextSceneLoaded;
        BenchListModifiers.OnGetStartDef.Add(OverrideStartDef);
    }

    protected override void DoUnload()
    {
        Host.GameEvents.OnNextSceneLoaded -= OnNextSceneLoaded;
        BenchListModifiers.OnGetStartDef.Remove(OverrideStartDef);
    }

    public RespawnInfo GetInteractableRespawnInfo() =>
        new(InteractableScene, CoordinateStartDef.RESPAWN_MARKER_NAME, 0, InteractableMapZone);

    public RespawnInfo ResolveReturnRespawnInfo() => ReturnDestination switch
    {
        Act2ReturnDestination.Cradle => new RespawnInfo(DefaultCradleReturnScene, CradleReturnMarkerName, 0, DefaultCradleReturnMapZone),
        Act2ReturnDestination.Terminus => BaseBenchList.Terminus.RespawnInfo.GetRespawnInfo(),
        Act2ReturnDestination.InteractableLocation => GetInteractableRespawnInfo(),
        Act2ReturnDestination.OriginalStartDef => BenchListModifiers.GetStartDef(),
        Act2ReturnDestination.Custom => CustomReturnRespawn
            ?? throw new InvalidOperationException($"{nameof(CustomReturnRespawn)} must be set when {nameof(ReturnDestination)} is {nameof(Act2ReturnDestination.Custom)}."),
        _ => new RespawnInfo(DefaultCradleReturnScene, CradleReturnMarkerName, 0, DefaultCradleReturnMapZone),
    };

    public void ReturnToAct2(bool transitionToScene = true)
    {
        if (transitionToScene && ReturnDestination == Act2ReturnDestination.Custom && CustomReturnRespawn is null)
        {
            throw new InvalidOperationException($"{nameof(CustomReturnRespawn)} must be set when {nameof(ReturnDestination)} is {nameof(Act2ReturnDestination.Custom)}.");
        }

        PlayerData pd = PlayerData.instance;
        SceneData? sceneData = SceneData.instance;

        if (Snapshot != null)
        {
            Snapshot.Restore(
                pd,
                sceneData,
                revertStartAct3Changes: RevertStartAct3Changes,
                revertBossAndWorldProgress: RevertBossAndWorldProgress,
                restoreRespawn: !transitionToScene);
            Snapshot = null;
        }
        else
        {
            LogWarn($"{nameof(ReturnToAct2Module)}: no Act 2 snapshot present; clearing core Act 3 flags only.");
            pd.blackThreadWorld = false;
            pd.act3_wokeUp = false;
            pd.act3_enclaveWakeSceneCompleted = false;
            pd.act3MapUpdated = false;
            QuestManager.IncrementVersion();
            CollectableItemManager.IncrementVersion();
        }

        if (transitionToScene)
        {
            RespawnInfo target = ResolveReturnRespawnInfo();
            target.SetRespawn();
            pd.extraRestZone = ExtraRestZones.None;
        }

        OnReturnedToAct2?.Invoke();

        if (transitionToScene)
        {
            ChangeScene.WarpToRespawn();
        }
    }

    private void OnStartAct3(Action<GameManager> orig, GameManager self)
    {
        PlayerData pd = self.playerData;
        bool capturedNew = Snapshot == null;
        if (capturedNew)
        {
            Snapshot = Act3StateSnapshot.Capture(pd, self.sceneData);
        }

        orig(self);
        if (capturedNew)
        {
            Snapshot!.RecordPostStartAct3JournalKills(pd);
        }
    }

    private delegate void On_GameManager_orig_GetRespawnInfo(GameManager self, out string scene, out string marker);

    private void OnGetRespawnInfo(On_GameManager_orig_GetRespawnInfo orig, GameManager self, out string scene, out string marker)
    {
        PlayerData? pd = self.playerData;
        if (pd != null && IsManagedRespawn(pd))
        {
            scene = pd.respawnScene;
            marker = pd.respawnMarkerName;
            return;
        }

        orig(self, out scene, out marker);
    }

    private bool IsManagedRespawn(PlayerData pd) =>
        (pd.respawnScene == DefaultCradleReturnScene && pd.respawnMarkerName == CradleReturnMarkerName)
        || (pd.respawnScene == InteractableScene && pd.respawnMarkerName == CoordinateStartDef.RESPAWN_MARKER_NAME);

    private RespawnInfo OverrideStartDef(RespawnInfo orig) =>
        PlayerDataAccess.blackThreadWorld ? GetInteractableRespawnInfo() : orig;

    private void OnNextSceneLoaded(SceneLoadedEventArgs args)
    {
        bool needCradleMarker = ReturnDestination == Act2ReturnDestination.Cradle
            || PlayerData.instance?.respawnMarkerName == CradleReturnMarkerName;
        if (args.Scene.name == DefaultCradleReturnScene
            && needCradleMarker
            && args.Scene.FindGameObjectByName(CradleReturnMarkerName) == null)
        {
            RespawnMarker rm = CoordinateStartDef.CreateRespawnMarker(args.Scene, respawnFacingRight: true, DefaultCradleReturnX, DefaultCradleReturnY);
            rm.gameObject.name = CradleReturnMarkerName;
        }

        if (args.Scene.name != InteractableScene)
        {
            return;
        }

        bool inAct3 = PlayerDataAccess.blackThreadWorld;
        bool needMarker = inAct3
            || ReturnDestination == Act2ReturnDestination.InteractableLocation
            || PlayerData.instance?.respawnMarkerName == CoordinateStartDef.RESPAWN_MARKER_NAME;
        if (needMarker && args.Scene.FindGameObjectByName(CoordinateStartDef.RESPAWN_MARKER_NAME) == null)
        {
            CoordinateStartDef.CreateRespawnMarker(args.Scene, respawnFacingRight: true, InteractableX, InteractableY);
        }

        if (!inAct3 || !SpawnInteractable)
        {
            return;
        }

        GameObject tablet = TabletContainer.InstantiateWeaverTablet(args.Scene, () => PromptText);
        tablet.name = "ItemChanger ReturnToAct2 Tablet";
        tablet.transform.position = new(InteractableX, InteractableY, 0f);
        tablet.SetActive(true);

        GameObject? inspectRegion = tablet.FindChild(name: "Inspect Region (1)");
        if (inspectRegion != null)
        {
            inspectRegion.AddComponent<ReturnToAct2TabletMarker>().Owner = this;
        }
        else
        {
            LogWarn($"{nameof(ReturnToAct2Module)}: spawned tablet missing 'Inspect Region (1)' child in {args.Scene.name}.");
        }
    }

    private static ReturnFlow HandleReturnTabletDialogue(BasicNPCBase self)
    {
        ReturnToAct2TabletMarker? marker = self.gameObject.GetComponent<ReturnToAct2TabletMarker>();
        if (marker?.Owner == null)
        {
            return ReturnFlow.None;
        }

        ReturnToAct2Module owner = marker.Owner;
        self.DisableInteraction();
        DialogueYesNoBox.Open(
            yes: () => owner.ReturnToAct2(transitionToScene: true),
            no: self.EndDialogue,
            returnHud: true,
            text: owner.PromptText);
        return ReturnFlow.SkipOriginal;
    }

    private sealed class ReturnToAct2TabletMarker : MonoBehaviour
    {
        public ReturnToAct2Module? Owner { get; set; }
    }
}
