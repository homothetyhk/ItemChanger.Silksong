using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace ItemChanger.Silksong.Extensions;

public static class UnityExtensions
{
    public static void DoNextFrame(this MonoBehaviour b, Action? a)
    {
        b.StartCoroutine(NextFrame(a));
    }

    private static IEnumerator NextFrame(Action? a)
    {
        yield return null;
        try
        {
            a?.Invoke();
        }
        catch (Exception e)
        {
            LogError(e.ToString());
            throw;
        }
    }

    public static void RemovePersistentListeners(this UnityEvent e)
    {
        for (int i = 0; i < e.GetPersistentEventCount(); i++)
            e.SetPersistentListenerState(i, UnityEventCallState.Off);
    }
}
