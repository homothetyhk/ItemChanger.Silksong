using Benchwarp.Data;
using ItemChanger.Silksong.Modules;

namespace ItemChangerTesting.ModuleTests;

internal class CouriersRasherTimerTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.ModuleTests,
        MenuName = "Courier's Rasher Timer",
        MenuDescription = "Tests CouriersRasherTimerModule timer disable, thresholds, and MaxHP override.",
        Revision = 2026123000,
    };

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Tut_02, PrimitiveGateNames.right1);
        Modules.Add<CouriersRasherTimerModule>();
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Give Rasher", GiveRasher);
        yield return ("Toggle DisableTimer", () => Toggle(m => m.DisableTimer = !m.DisableTimer));
        yield return ("Set MaxHP = 4", () => Toggle(m => m.MaxHP = m.MaxHP == 4 ? null : 4));
        yield return ("Set StopAbove = 7", () => Toggle(m => m.TimerStopAboveThreshold = m.TimerStopAboveThreshold == 7 ? null : 7));
        yield return ("Set StopBelow = 1", () => Toggle(m => m.TimerStopBelowThreshold = m.TimerStopBelowThreshold == 1 ? null : 1));
        yield return ("Take Hit", () => DeliveryQuestItem.TakeHit(1));
    }

    private void Toggle(Action<CouriersRasherTimerModule> update)
    {
        if (Modules.Get<CouriersRasherTimerModule>() is { } mod)
        {
            update(mod);
        }
    }

    private void GiveRasher()
    {
        if (CollectableItemManager.GetItemByName(CouriersRasherTimerModule.CouriersRasherItemName) is not DeliveryQuestItemStandalone rasher)
        {
            return;
        }
        if (rasher.CollectedAmount > 0)
        {
            rasher.Take(rasher.CollectedAmount, showCounter: false);
        }
        int target = Modules.Get<CouriersRasherTimerModule>()?.MaxHP ?? rasher.TargetCount;
        CollectableItemManager.AddItem(rasher, target);
        HeroController.instance.SetupDeliveryItems();
        EventRegister.SendEvent(EventRegisterEvents.DeliveryHudRefresh);
    }
}
