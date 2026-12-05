using ItemChanger.Events.Args;
using ItemChanger.Items;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;

namespace ItemChanger.Silksong.Tags.SpecialItemTags;

[ItemTag]
public class ReplaceCurveclawTag : Tag
{
    private Item? _item;

    protected override void DoLoad(TaggableObject parent)
    {
        _item = (parent as Item);
        _item?.OnGive += ReplaceCurveclaw;
    }

    protected override void DoUnload(TaggableObject parent)
    {
        _item?.OnGive -= ReplaceCurveclaw;
        _item = null;
    }

    private void ReplaceCurveclaw(ReadOnlyGiveEventArgs args)
    {
        ToolItem curveclaw = ToolItemManager.GetToolByName("Curve Claws");
        ToolItem curvesickle = ToolItemManager.GetToolByName("Curve Claws Upgraded");
        curvesickle.Unlock(popupFlags: ToolItem.PopupFlags.None);

        if (curveclaw.IsEquipped)
        {
            ToolItemManager.ReplaceToolEquips(curveclaw, curvesickle);
            ToolItemManager.Instance.queueAttackToolsChanged = true;
            curvesickle.SavedData = curvesickle.SavedData with { AmountLeft = curveclaw.SavedData.AmountLeft };
            ToolItemManager.SendEquippedChangedEvent(force: false);
            ToolItemManager.ReportAllBoundAttackToolsUpdated();
        }
        else
        {
            // Deselect curveclaw if it is the pending 'new tool' selection, otherwise it won't disappear from inventory.
            curveclaw.HasBeenSeen = true;
            if (curveclaw is IToolExtraNew { HasExtraNew: true } extraNew)
                extraNew.SetExtraSeen();
            if (ToolItemManager.UnlockedTool == curveclaw)
                ToolItemManager.UnlockedTool = null;
        }

        curveclaw.Lock();
    }
}
