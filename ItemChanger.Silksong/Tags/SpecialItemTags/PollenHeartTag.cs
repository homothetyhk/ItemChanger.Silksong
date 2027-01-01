using ItemChanger.Items;
using ItemChanger.Placements;
using ItemChanger.Silksong.Assets;
using ItemChanger.Tags.Constraints;
using UnityEngine;

namespace ItemChanger.Silksong.Tags.SpecialItemTags;

[ItemTag]
public class PollenHeartTag : HeartbeatTag
{
    public override void ModifyShinyContainer(Placement placement, Item item, CollectableItemPickup shiny)
    {
        base.ModifyShinyContainer(placement, item, shiny);
        CloneDisplayEffect(GameObjectKeys.POLLEN_HEART_PARTICLES().GetPrefab(), shiny);
    }

    public override bool GetAlternateColors(out Color spriteColor, out Color waveColor)
    {
        spriteColor = new(0.831f, 0.749f, 0.513f);
        waveColor = new(1, 0.926f, 0.722f);
        return true;
    }
}
