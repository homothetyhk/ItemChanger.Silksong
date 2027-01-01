using ItemChanger.Enums;
using ItemChanger.Items;
using ItemChanger.Silksong.Items;

namespace ItemChangerTesting.ModuleTests;

internal class MemoryCurrencyTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.ModuleTests,
        MenuName = "Memory Currency",
        MenuDescription = "Verifies rosaries and shell shards earned during a memory state persist after PreMemoryState.Apply.",
        Revision = 2026123100,
    };

    public override void Setup(TestArgs args)
    {
        CommonLocations.StartInBonebottom();
        Profile.AddPlacement(CommonLocations.GetBonebottomLocation(0).Wrap().Add(RosariesItem.MakeRosariesItem(50)));
        Profile.AddPlacement(CommonLocations.GetBonebottomLocation(1).Wrap().Add(ShellShardsItem.MakeShellShardsItem(25)));
    }

    public override IEnumerable<(string, Action)> TestMethods() =>
    [
        ("Toggle PreMemoryState", ToggleMemoryState),
        ("Grant 50 Rosaries", () => Grant(RosariesItem.MakeRosariesItem(50))),
        ("Grant 25 Shell Shards", () => Grant(ShellShardsItem.MakeShellShardsItem(25))),
    ];

    private static void ToggleMemoryState()
    {
        var pd = PlayerData.instance;
        if (!pd.HasStoredMemoryState)
        {
            pd.PreMemoryState = HeroItemsState.Record(HeroController.instance);
            pd.HasStoredMemoryState = true;
        }
        else
        {
            pd.PreMemoryState.Apply(HeroController.instance);
            pd.HasStoredMemoryState = false;
        }
        Log($"HasStoredMemoryState={pd.HasStoredMemoryState} geo={pd.geo}/{pd.PreMemoryState.Rosaries} shards={pd.ShellShards}/{pd.PreMemoryState.ShellShards}");
    }

    private static void Grant(Item item)
    {
        item.GiveImmediate(new GiveInfo { FlingType = FlingType.DirectDeposit });
        var pd = PlayerData.instance;
        Log($"Granted {item.Name} geo={pd.geo}/{pd.PreMemoryState.Rosaries} shards={pd.ShellShards}/{pd.PreMemoryState.ShellShards}");
    }

    private static void Log(string msg) => ItemChangerTestingPlugin.Instance.Logger.LogInfo($"[MemoryCurrencyTest] {msg}");
}
