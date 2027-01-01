using GlobalSettings;
using ItemChanger.Modules;

namespace ItemChanger.Silksong.Modules;

/// <summary>
/// Updates <see cref="PlayerData.PreMemoryState"/> when rosaries or shell shards are gained inside a memory scene
/// so currency earned during a memory persists after leaving it.
/// </summary>
public class PreserveMemoryCurrencyModule : Module
{
    protected override void DoLoad()
    {
        Using(Md.PlayerData.AddGeo.Postfix(OnAddGeo));
        Using(Md.PlayerData.AddShards.Postfix(OnAddShards));
    }

    protected override void DoUnload() { }

    private static void OnAddGeo(PlayerData self, ref int amount) =>
        AddToPreMemoryState(self, amount, CurrencyType.Money);

    private static void OnAddShards(PlayerData self, ref int amount) =>
        AddToPreMemoryState(self, amount, CurrencyType.Shard);

    private static void AddToPreMemoryState(PlayerData pd, int amount, CurrencyType type)
    {
        if (amount <= 0 || !pd.HasStoredMemoryState || !pd.PreMemoryState.IsRecorded) return;

        HeroItemsState state = pd.PreMemoryState;
        int cap = Gameplay.GetCurrencyCap(type);
        if (type == CurrencyType.Money)
            state.Rosaries = (int)Math.Min((long)state.Rosaries + amount, cap);
        else if (type == CurrencyType.Shard)
            state.ShellShards = (int)Math.Min((long)state.ShellShards + amount, cap);
        pd.PreMemoryState = state;
    }
}
