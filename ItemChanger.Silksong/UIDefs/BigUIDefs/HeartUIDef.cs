using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Enums;
using ItemChanger.Silksong.Assets;
using ItemChanger.Silksong.Modules;
using Silksong.FsmUtil;
using UnityEngine;

namespace ItemChanger.Silksong.UIDefs.BigUIDefs;

public class HeartUIDef : ControlRelinquishedUIDef
{
    public override MessageType RequiredMessageType => MessageType.LargePopup;

    public required string HeartType { get; init; }

    public float HastenFactor { get; init; } = 2.4f;

    public override void DoSendMessage(Action? callback)
    {
        GameObject msg = GameObjectKeys.HEART_GET_PROMPT().InstantiateInCurrentScene();
        msg.AddComponent<UIProxyControlBlockerComponent>();
        msg.GetComponent<Animator>().speed = HastenFactor;
        msg.AddComponent<RemoveBackboardWhenDamaged>().BackboardName = "BG";

        // Hasten.
        PlayMakerFSM fsm = msg.LocateMyFSM("Msg Control")!;
        fsm.MustGetState("Wait").GetFirstActionOfType<Wait>()!.time.Value /= HastenFactor;
        FsmState stopUp = fsm.MustGetState("Stop Up");
        foreach (var group in stopUp.GetActionsOfType<FadeNestedFadeGroup>())
            group.FadeTime.Value /= HastenFactor;
        stopUp.GetFirstActionOfType<Wait>()!.time.Value /= HastenFactor;
        fsm.MustGetState("Down").GetFirstActionOfType<TransitionToAudioSnapshot>()!.transitionTime.Value /= HastenFactor;
        FsmState done = fsm.MustGetState("Done");
        done.GetFirstActionOfType<Wait>()!.time.Value /= HastenFactor;
        done.RemoveActionsOfType<RecycleSelf>();
        done.AddMethod(_ =>
        {
            UObject.Destroy(msg);
            callback?.Invoke();
        });

        msg.SetActive(true);
        fsm.SendEvent(HeartType);
    }
}
