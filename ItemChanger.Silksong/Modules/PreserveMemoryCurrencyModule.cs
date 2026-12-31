using GlobalSettings;
using HarmonyLib;
using ItemChanger.Modules;

namespace ItemChanger.Silksong.Modules;

/// <summary>
/// Updates <see cref="PlayerData.PreMemoryState"/> when rosaries or shell shards are gained inside a memory scene
/// so currency earned during a memory persists after leaving it.
/// </summary>
public class PreserveMemoryCurrencyModule : Module
{
    protected override void DoLoad() => Using(new HarmonyPatchGroup() { typeof(Patches) });

    protected override void DoUnload() { }

    [HarmonyPatch]
    private static class Patches
    {
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.AddGeo))]
        [HarmonyPrefix]
        private static void Prefix_AddGeo(PlayerData __instance, out int __state) => __state = __instance.geo;

        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.AddGeo))]
        [HarmonyPostfix]
        private static void Postfix_AddGeo(PlayerData __instance, int __state) =>
            AddToPreMemoryState(__instance, __instance.geo - __state, CurrencyType.Money);

        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.AddShards))]
        [HarmonyPrefix]
        private static void Prefix_AddShards(PlayerData __instance, out int __state) => __state = __instance.ShellShards;

        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.AddShards))]
        [HarmonyPostfix]
        private static void Postfix_AddShards(PlayerData __instance, int __state) =>
            AddToPreMemoryState(__instance, __instance.ShellShards - __state, CurrencyType.Shard);

        private static void AddToPreMemoryState(PlayerData pd, int delta, CurrencyType type)
        {
            if (delta <= 0 || !pd.HasStoredMemoryState || !pd.PreMemoryState.IsRecorded) return;

            HeroItemsState state = pd.PreMemoryState;
            int cap = Gameplay.GetCurrencyCap(type);
            if (type == CurrencyType.Money)
                state.Rosaries = Math.Min(state.Rosaries + delta, cap);
            else if (type == CurrencyType.Shard)
                state.ShellShards = Math.Min(state.ShellShards + delta, cap);
            pd.PreMemoryState = state;
        }
    }
}
