using ItemChanger.Extensions;
using ItemChanger.Items;
using ItemChanger.Placements;
using ItemChanger.Silksong.Assets;
using ItemChanger.Silksong.Containers;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;
using UnityEngine;

namespace ItemChanger.Silksong.Tags;

/// <summary>
/// Item tag which runs a custom action at the end of
/// <see cref="ShinyContainer.ModifyContainerInPlace(UnityEngine.GameObject, ItemChanger.Containers.ContainerInfo)"/>,
/// if the parent item is assigned to be given from the shiny.
/// </summary>
[ItemTag]
public abstract class ShinyModifierTag : Tag
{
    public abstract void ModifyShinyContainer(Placement placement, Item item, CollectableItemPickup shiny);

    /// <summary>
    /// Choose alternate colors for the shiny.
    /// </summary>
    public virtual bool GetAlternateColors(out Color spriteColor, out Color waveColor)
    {
        spriteColor = Color.white;
        waveColor = Color.white;
        return false;
    }

    protected static GameObject CloneDisplayEffect(GameObject template, CollectableItemPickup shiny)
    {
        GameObject? extraEffects = shiny.extraEffects;
        if (extraEffects == null)
        {
            extraEffects = shiny.gameObject.scene.NewGameObject();
            extraEffects.name = "Item Display Folder";
            extraEffects.transform.SetParent(shiny.transform);
            extraEffects.transform.localPosition = Vector3.zero;
            shiny.extraEffects = extraEffects;
        }

        GameObject fx = UObject.Instantiate(template, extraEffects.transform);
        fx.transform.localPosition = Vector3.zero;
        fx.transform.localScale = Vector3.one;
        fx.SetActive(true);
        return fx;
    }
}
