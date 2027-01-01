using ItemChanger.Modules;
using MonoDetour.DetourTypes;
using UnityEngine;

namespace ItemChanger.Silksong.Modules;

/// <summary>
/// Modifies the decay timer and optional max HP of the Courier's Rasher (<c>Courier Supplies Gourmand</c>).
/// </summary>
[SingletonModule]
public sealed class CouriersRasherTimerModule : Module
{
    internal const string CouriersRasherItemName = "Courier Supplies Gourmand";

    private bool disableTimer;
    private int? maxHP;
    private bool unloading;
    private DeliveryQuestItemStandalone? cachedRasher;
    private int? originalTargetCount;

    public bool DisableTimer
    {
        get => disableTimer;
        set
        {
            if (disableTimer == value) return;
            disableTimer = value;
            RefreshDeliveryState();
        }
    }

    public int? MaxHP
    {
        get => maxHP;
        set
        {
            if (maxHP == value) return;
            maxHP = value;
            if (Loaded)
            {
                SyncMaxHP();
                RefreshDeliveryState();
            }
        }
    }

    /// <summary>Pauses the timer when current HP is <c>&gt;=</c> this value (inclusive).</summary>
    public int? TimerStopAboveThreshold { get; set; }
    /// <summary>Pauses the timer when current HP is <c>&lt;=</c> this value (inclusive), yielding <c>MaxHP - TimerStopAboveThreshold + TimerStopBelowThreshold</c> safe 1-HP hits when non-overlapping.</summary>
    public int? TimerStopBelowThreshold { get; set; }

    public bool ShouldPauseTimer(int currentHP)
    {
        if (DisableTimer) return true;
        if (TimerStopAboveThreshold is int above && currentHP >= above) return true;
        if (TimerStopBelowThreshold is int below && currentHP <= below) return true;
        return false;
    }

    protected override void DoLoad()
    {
        unloading = false;
        Using(Md.DeliveryQuestItem.GetChunkDuration.Postfix(OverrideChunkDuration));
        Using(Md.DeliveryQuestItem.BreakTimedNoEffects.ControlFlowPrefix(SkipBreakTimedIfPaused));
        Using(Md.DeliveryQuestItem.GetActiveItems.Postfix(OverrideActiveItemMaxHP));
        Using(Md.HeroController.TickDeliveryItems.ControlFlowPrefix(TickDeliveryItemsPrefix));
        Using(Md.CollectableItemManager.AddItem.ControlFlowPrefix(ClampRasherAddAmount));
        SyncMaxHP();
        RefreshDeliveryState();
    }

    protected override void DoUnload()
    {
        // Using(...) hooks are disposed after DoUnload returns.
        unloading = true;
        RestoreMaxHP();
        RefreshDeliveryState();
    }

    private static bool IsCouriersRasher(CollectableItem? item)
        => item != null && item.name == CouriersRasherItemName;

    private static int GetCurrentCount(DeliveryQuestItem.ActiveItem activeItem)
        => activeItem.Quest ? activeItem.CurrentCount : activeItem.Item.CollectedAmount;

    private void SyncMaxHP()
    {
        if (unloading) return;
        if (cachedRasher == null && CollectableItemManager.UnsafeInstance != null)
        {
            cachedRasher = CollectableItemManager.GetItemByName(CouriersRasherItemName) as DeliveryQuestItemStandalone;
            if (cachedRasher != null)
            {
                originalTargetCount = cachedRasher.targetCount;
            }
        }

        if (cachedRasher != null && originalTargetCount is int orig)
        {
            // Mutate backing field directly because JIT can inline TargetCount's getter.
            int target = MaxHP is int configured && configured >= 1 ? configured : orig;
            if (cachedRasher.targetCount != target)
            {
                cachedRasher.targetCount = target;
                DeliveryQuestItem.activeItemsCache.UpdateCache(null, -1);
            }
        }
    }

    private void RestoreMaxHP()
    {
        if (cachedRasher != null && originalTargetCount is int orig)
        {
            cachedRasher.targetCount = orig;
            DeliveryQuestItem.activeItemsCache.UpdateCache(null, -1);
        }
        cachedRasher = null;
        originalTargetCount = null;
    }

    private void OverrideActiveItemMaxHP(ref IEnumerable<DeliveryQuestItem.ActiveItem> returnValue)
    {
        if (unloading || MaxHP is not int configured || configured < 1) return;
        SyncMaxHP();
        if (returnValue is DeliveryQuestItem.ActiveItem[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (IsCouriersRasher(arr[i].Item))
                {
                    arr[i].MaxCount = configured;
                }
            }
        }
    }

    private void RefreshDeliveryState()
    {
        if (Loaded && HeroController.UnsafeInstance is { } hero)
        {
            hero.SetupDeliveryItems();
        }
    }

    private void OverrideChunkDuration(DeliveryQuestItem self, ref int maxCount, ref float returnValue)
    {
        if (!unloading && DisableTimer && IsCouriersRasher(self))
        {
            returnValue = 0f;
        }
    }

    private ReturnFlow SkipBreakTimedIfPaused()
    {
        if (unloading) return ReturnFlow.None;

        bool hasRasher = false;
        bool shouldSkipRasher = false;
        foreach (DeliveryQuestItem.ActiveItem activeItem in DeliveryQuestItem.GetActiveItems())
        {
            if (IsCouriersRasher(activeItem.Item))
            {
                hasRasher = true;
                shouldSkipRasher = ShouldPauseTimer(GetCurrentCount(activeItem));
                break;
            }
        }

        if (!hasRasher || !shouldSkipRasher) return ReturnFlow.None;

        // Preserve vanilla BreakTimedNoEffects behavior for other timed delivery items.
        PlayerData pd = PlayerData.instance;
        foreach (DeliveryQuestItem.ActiveItem activeItem in DeliveryQuestItem.GetActiveItems())
        {
            if (IsCouriersRasher(activeItem.Item) || activeItem.Item.totalTimer <= 0f) continue;
            if ((bool)activeItem.Quest)
            {
                if (activeItem.Quest.WasEverCompleted)
                {
                    activeItem.Quest.SilentlyComplete();
                }
                else
                {
                    pd.QuestCompletionData.SetData(activeItem.Quest.name, default(QuestCompletionData.Completion));
                }
                QuestManager.IncrementVersion();
            }
            activeItem.Item.Take(activeItem.Item.CollectedAmount, showCounter: false);
            pd.BelltownCouriersBrokenDlgQueued = true;
        }

        return ReturnFlow.SkipOriginal;
    }

    private ReturnFlow TickDeliveryItemsPrefix(HeroController self)
    {
        if (unloading) return ReturnFlow.None;

        var deliveries = self.currentTimedDeliveries;
        if (deliveries == null) return ReturnFlow.None;

        bool pauseAnyRasher = false;
        for (int i = deliveries.Count - 1; i >= 0; i--)
        {
            DeliveryQuestItem.ActiveItem activeItem = deliveries[i].Item;
            if (IsCouriersRasher(activeItem.Item) && ShouldPauseTimer(GetCurrentCount(activeItem)))
            {
                pauseAnyRasher = true;
                break;
            }
        }

        if (!pauseAnyRasher) return ReturnFlow.None;

        for (int i = deliveries.Count - 1; i >= 0; i--)
        {
            HeroController.DeliveryTimer timer = deliveries[i];
            int currentCount = GetCurrentCount(timer.Item);
            if (IsCouriersRasher(timer.Item.Item) && ShouldPauseTimer(currentCount)) continue;

            timer.TimeLeft -= Time.deltaTime;
            if (timer.TimeLeft > 0f)
            {
                deliveries[i] = timer;
            }
            else
            {
                timer.Item.CurrentCount = currentCount;
                DeliveryQuestItem.TakeHitForItem(timer.Item, hitEffect: false);
            }
        }

        return ReturnFlow.SkipOriginal;
    }

    private ReturnFlow ClampRasherAddAmount(ref CollectableItem item, ref int amount)
    {
        if (unloading) return ReturnFlow.None;
        if (MaxHP is int maxHP && maxHP >= 1 && IsCouriersRasher(item) && amount > 0)
        {
            SyncMaxHP();
            int remaining = maxHP - item.CollectedAmount;
            if (remaining <= 0) return ReturnFlow.SkipOriginal;
            if (amount > remaining) amount = remaining;
        }
        return ReturnFlow.None;
    }
}
