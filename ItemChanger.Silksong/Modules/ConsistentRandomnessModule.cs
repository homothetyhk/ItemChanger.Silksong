using ItemChanger.Modules;

namespace ItemChanger.Silksong.Modules;

/// <summary>
/// Module that provides a way to generate random numbers that are consistent for fixed inputs.
/// </summary>
[SingletonModule]
public sealed class ConsistentRandomnessModule : Module
{
    // TODO - this should be derived from the seed in rando
    public int Seed { get; set; } = (new Random()).Next(int.MinValue, int.MaxValue);

    protected override void DoLoad() { }

    protected override void DoUnload() { }

    private uint Hash(string key)
    {
        uint hash = (uint)Seed ^ 2166136261U;

        if (key != null)
        {
            foreach (char c in key)
            {
                hash ^= (uint)c;
                hash *= 16777619U;
            }
        }

        return hash;
    }

    private static void UpdateHash(ref uint hash)
    {
        hash ^= hash >> 16;
        hash *= 0x85ebca6b;
        hash ^= hash >> 13;
        hash *= 0xc2b2ae35;
        hash ^= hash >> 16;
    }

    private static int Choose(uint hash, int min, int max)
    {
        int range = max - min + 1;
        return min + (int)(hash % (uint)range);
    }

    /// <summary>
    /// Generate a random number between <paramref name="min"/> and <paramref name="max"/> inclusive,
    /// which is consistent for fixed inputs and <see cref="Seed"/>.
    /// 
    /// The random numbers generated for a fixed <paramref name="key"/> are correlated,
    /// so the key should be changed if the bounds change.
    /// </summary>
    public int Choose(string key, int min, int max)
    {
        uint hash = Hash(key);
        UpdateHash(ref hash);
        return Choose(hash, min, max);
    }

    /// <summary>
    /// Shuffle `list` randomly, in a manner consistent for fixed inputs `key` and <see cref="Seed"/>.
    /// If doing multiple independent shuffles, use different keys.
    /// </summary>
    public void Shuffle<T>(string key, List<T> list)
    {
        uint hash = Hash(key);
        for (int i = 0; i < list.Count - 1; i++)
        {
            int j = Choose(hash, i, list.Count - 1);
            (list[i], list[j]) = (list[j], list[i]);
            UpdateHash(ref hash);
        }
    }
}
