using Benchwarp.Data;
using ItemChanger;
using ItemChanger.Enums;
using ItemChanger.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Tags;

namespace ItemChangerTesting.LocationTests;

// Wiki: https://hollowknight.wiki/w/Creige
//       https://hollowknight.wiki/w/Crawbug_Clearing
//       https://hollowknight.wiki/w/Vintage_Nectar
internal class CreigeLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Creige Location",
        MenuDescription = "Tests giving various persistent items from Crafting_Kit__Creige.",
        Revision = 2026123100
    };

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Halfway_01, PrimitiveGateNames.right1);
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Crafting_Kit__Creige)!.Wrap()
            .WithVariousItems()
            .WithAllPersistent());
    }

    public override IEnumerable<(string, Action)> TestMethods() =>
    [
        ("Complete Crawbug Clearing", () => { QuestUtil.SetCompleted(Quests.Crow_Feathers_Pre); QuestUtil.SetCompleted(Quests.Crow_Feathers); }),
        ("Accept Great Gourmand", () => { if (PlayerData.instance is { } pd) { pd.SetBool(nameof(pd.MetHalfwayBartender), true); pd.SetBool(nameof(pd.HalfwayNectarPaid), false); pd.SetBool(nameof(pd.GourmandGivenNectar), false); } QuestUtil.SetAccepted(Quests.Great_Gourmand); }),
        ("Refresh Persistent Items", () => { foreach (Item item in ItemChangerHost.Singleton.ActiveProfile?.GetPlacement(LocationNames.Crafting_Kit__Creige)?.Items ?? []) if (item.GetTag<PersistentItemTag>()?.Persistence == Persistence.Persistent) item.RefreshObtained(); }),
    ];

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        if (PlayerData.instance is not { } pd) return;

        pd.SetInt(nameof(pd.nailUpgrades), 4);
        pd.SetInt(nameof(pd.maxHealthBase), 99);
        pd.SetInt(nameof(pd.maxHealth), 99);
        pd.SetInt(nameof(pd.health), 99);
        pd.SetInt(nameof(pd.geo), 9999);
        pd.SetBool(nameof(pd.spinnerDefeated), true);
        pd.SetBool(nameof(pd.hasBrolly), true);
        pd.SetBool(nameof(pd.hasChargeSlash), true);
        pd.SetBool(nameof(pd.hasDash), true);
        pd.SetBool(nameof(pd.hasDoubleJump), true);
        pd.SetBool(nameof(pd.hasHarpoonDash), true);
        pd.SetBool(nameof(pd.hasNeedolin), true);
        pd.SetBool(nameof(pd.hasNeedolinMemoryPowerup), true);
        pd.SetBool("hasSilkSpoolAppeared", true);
        pd.SetBool(nameof(pd.hasSuperJump), true);
        pd.SetBool(nameof(pd.hasWalljump), true);

        QuestUtil.SetReadyToComplete(Quests.Crow_Feathers_Pre);
        QuestUtil.SetReadyToComplete(Quests.Crow_Feathers);
    }
}
