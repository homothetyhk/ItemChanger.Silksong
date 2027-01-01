namespace ItemChangerTesting.LocationTests;

internal static class MooshkaTestHelpers
{
    public static readonly string[] VanillaFleaPDBools =
    [
        "SavedFlea_Bone_06",
        "SavedFlea_Dock_16",
        "SavedFlea_Bone_East_05",
        "SavedFlea_Bone_East_17b",
        "SavedFlea_Ant_03",
        "SavedFlea_Greymoor_15b",
        "SavedFlea_Greymoor_06",
        "SavedFlea_Shellwood_03",
        "SavedFlea_Bone_East_10_Church",
        "SavedFlea_Coral_35",
        "SavedFlea_Dust_12",
        "SavedFlea_Dust_09",
        "SavedFlea_Belltown_04",
        "SavedFlea_Crawl_06",
        "SavedFlea_Slab_Cell",
        "SavedFlea_Shadow_28",
        "SavedFlea_Dock_03d",
        "SavedFlea_Under_23",
        "SavedFlea_Shadow_10",
        "SavedFlea_Song_14",
        "SavedFlea_Coral_24",
        "SavedFlea_Peak_05c",
        "SavedFlea_Library_09",
        "SavedFlea_Song_11",
        "SavedFlea_Library_01",
        "SavedFlea_Under_21",
        "SavedFlea_Slab_06",
        "CaravanLechSaved",
        "MetTroupeHunterWild",
        "tamedGiantFlea",
    ];

    public static void SetVanillaFleaCount(int count)
    {
        for (int i = 0; i < VanillaFleaPDBools.Length; i++)
        {
            PlayerData.instance.SetBool(VanillaFleaPDBools[i], i < count);
        }
    }

    public static void RefreshPersistentItems(ItemChanger.ItemChangerProfile profile, params string[] placementNames)
    {
        foreach (string name in placementNames)
        {
            if (profile.GetPlacement(name) is { } pmt)
            {
                foreach (ItemChanger.Items.Item item in pmt.Items)
                {
                    item.RefreshObtained();
                }
            }
        }
    }
}
