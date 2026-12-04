using ItemChanger.Items;
using ItemChanger.Placements;
using ItemChanger.Silksong.Assets;
using ItemChanger.Tags.Constraints;

namespace ItemChanger.Silksong.Tags.SpecialItemTags;

[ItemTag]
public class HeartbeatTag : ShinyModifierTag
{
    public override void ModifyShinyContainer(Placement placement, Item item, CollectableItemPickup shiny) => CloneDisplayEffect(GameObjectKeys.HEARTBEAT_AUDIO().GetPrefab(), shiny);
}
