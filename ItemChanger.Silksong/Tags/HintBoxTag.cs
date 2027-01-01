using HarmonyLib;
using ItemChanger.Extensions;
using ItemChanger.Locations;
using ItemChanger.Placements;
using ItemChanger.Serialization;
using ItemChanger.Silksong.Components;
using ItemChanger.Silksong.Util;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Tags;

public interface IHintBoxTag
{
    bool DisplayTest();
    string? GetText();
    void OnDisplay(string? text);
}

[LocationTag, PlacementTag]
public class FixedTextHintBoxTag : Tag, IHintBoxTag
{
    public required IValueProvider<string> Text { get; init; }

    public bool DisplayTest() => true;

    public string? GetText() => Text.Value;

    public void OnDisplay(string? text) { }
}

/// <summary>
/// Tag to display the items at a placement.
/// </summary>
[LocationTag, PlacementTag]
public class PlacementItemsHintBoxTag : Tag, IHintBoxTag
{
    private Placement? _placement;

    protected override void DoLoad(TaggableObject parent)
    {
        if (parent is Placement p)
        {
            _placement = p;
        }
        else if (parent is Location loc)
        {
            _placement = loc.Placement;
        }
    }

    protected override void DoUnload(TaggableObject parent)
    {
        _placement = null;
    }

    public bool DisplayTest() => _placement?.AllObtained() == false;

    public string? GetText() => _placement?.GetUIName();

    public void OnDisplay(string? text) => _placement?.OnPreview(text ?? "??NONE??");
}

[LocationTag]
public class PlacementItemsDeepMemoryHintBoxTag : Tag
{
    public required string SceneName { get; init; }
    public required string DeepMemoryObjectName { get; init; }

    private Placement? _placement;

    private static readonly RefCountedDisposable patches = new(() => new HarmonyPatchGroup { typeof(Patches) });

    protected override void DoLoad(TaggableObject parent)
    {
        if (parent is Location loc)
            _placement = loc.Placement;

        Using(new SceneEditGroup { { SceneName, ShowHintBox } });
        Using(patches.Ref());
    }

    protected override void DoUnload(TaggableObject parent) => _placement = null;

    private void ShowHintBox(Scene scene)
    {
        if (_placement == null)
            return;

        GameObject? obj = scene.FindGameObject(DeepMemoryObjectName);
        if (obj == null || !obj.TryGetComponent(out DeepMemoryApproachEffect effect))
        {
            SilksongHost.Instance.Logger.LogWarn($"Could not find {nameof(DeepMemoryApproachEffect)} '{DeepMemoryObjectName}' in {scene.name}.");
            return;
        }

        HintBox box = obj.AddComponent<HintBox>();
        box.DisplayTest = () => !_placement.AllObtained();
        box.GetDisplayText = _placement.GetUIName;
        box.OnDisplay += text => _placement.OnPreview(text ?? "??NONE??");
        box.UseColliders = false;
    }

    [HarmonyPatch]
    private static class Patches
    {
        [HarmonyPatch(typeof(DeepMemoryApproachEffect), nameof(DeepMemoryApproachEffect.SetInside))]
        [HarmonyPrefix]
        private static bool SetInside(DeepMemoryApproachEffect __instance, ref bool isInside)
        {
            if (!__instance.gameObject.TryGetComponent(out HintBox box))
                return true;

            box.ShowText(isInside);
            if (!isInside)
                return true;

            // Don't clear text when adding ourselves as a blocker; this hides the hint text.
            if (__instance.activeWhileInside != null)
                __instance.activeWhileInside.SetActive(isInside);

            // Add the blocker without clearing text.
            NeedolinMsgBox._instance.blockers.Add(__instance);
            return false;
        }
    }
}

public static class HintBoxExtensions
{
    public static void Apply(this HintBox box, IHintBoxTag tag)
    {
        box.DisplayTest = tag.DisplayTest;
        box.GetDisplayText = tag.GetText;
        box.OnDisplay += tag.OnDisplay;
    }
}
