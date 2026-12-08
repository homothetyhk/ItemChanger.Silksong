using HarmonyLib;
using ItemChanger.Modules;
using Silksong.UnityHelper.Extensions;
using UnityEngine;

namespace ItemChanger.Silksong.Modules;

/// <summary>
/// Module to allow easy acceleration of tk2dSpriteanimators.
/// </summary>
[SingletonModule]
public class Tk2dAnimationAcceleratorModule : Module
{
    protected override void DoLoad() { }

    protected override void DoUnload() { }

    [HarmonyPatch]
    private static class Patches
    {
        [HarmonyPatch(typeof(tk2dSpriteAnimator), nameof(tk2dSpriteAnimator.UpdateAnimation))]
        [HarmonyPrefix]
        private static bool UpdateAnimation(tk2dSpriteAnimator __instance, ref float deltaTime)
        {
            if (__instance.gameObject.TryGetComponent(out Tk2dSpriteAnimatorAccelerator accel))
                deltaTime *= accel.Factor;

            return true;
        }
    }
}

file class Tk2dSpriteAnimatorAccelerator : MonoBehaviour
{
    public float Factor = 1;
}

public static class Tk2dAnimationAcceleratorModuleExtensions
{
    extension(tk2dSpriteAnimator self)
    {
        public float Speed
        {
            get => self.gameObject.TryGetComponent(out Tk2dSpriteAnimatorAccelerator accel) ? accel.Factor : 1;
            set => self.gameObject.GetOrAddComponent<Tk2dSpriteAnimatorAccelerator>().Factor = value;
        }
    }
}
