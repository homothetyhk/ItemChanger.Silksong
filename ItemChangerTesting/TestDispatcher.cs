using ItemChanger;
using ItemChanger.Silksong.Modules;
using System.Collections;
using UnityEngine;

namespace ItemChangerTesting;

internal static class TestDispatcher
{
    private static IEnumerator Init()
    {
        int saveSlot = ItemChangerTestingPlugin.Instance.cfgSaveSlot.Value;
        GameManager.instance.profileID = saveSlot;

        // Start clearing the save file first so hiding the menu can proceed async.
        bool? cleared = null;
        GameManager.instance.ClearSaveFile(saveSlot, b => cleared = b);
        yield return UIManager.instance.StartCoroutine(UIManager.instance.HideCurrentMenu());

        yield return new WaitUntil(() => cleared.HasValue);
        if (!cleared!.Value)
        {
            ItemChangerTestingPlugin.Instance.Logger.LogError($"Failed to clear save slot {saveSlot}.");
            yield break;
        }

        ItemChangerHost.Singleton.ActiveProfile?.Dispose();
        ItemChangerProfile profile = new(host: ItemChangerHost.Singleton);
        profile.Modules.GetOrAdd<ConsistentRandomnessModule>().Seed = 12345;
    }

    private static IEnumerator StartAfterSQ(Test t)
    {
        yield return UIManager.instance.HideCurrentMenu();
        yield return GameManager.instance.ReturnToMainMenu(true, forceMainMenu: true);
        yield return new WaitWhile(() =>
        {
            return GameManager.SilentInstance is not GameManager gm || gm == null || !gm.IsMenuScene();
        });
        StartTest(t);
    }

    private static IEnumerator StartTestRoutine(Test t)
    {
        yield return ItemChangerTestingPlugin.Instance.StartCoroutine(Init());
        ItemChangerHost.Singleton.ActiveProfile!.Modules.Add(t);
        t.Setup(new());
        UIManager.instance.StartNewGame(permaDeath: t.PermadeathMode, bossRush: false);
    }

    public static void StartTest(Test t)
    {
        if (!GameManager.instance.IsMenuScene())
            ItemChangerTestingPlugin.Instance.StartCoroutine(StartAfterSQ(t));
        else
            ItemChangerTestingPlugin.Instance.StartCoroutine(StartTestRoutine(t));
             return;
    }
}
