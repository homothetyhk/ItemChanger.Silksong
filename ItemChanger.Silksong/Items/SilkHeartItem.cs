using ItemChanger.Containers;
using ItemChanger.Items;
using ItemChanger.Silksong.Containers;
using PrepatcherPlugin;
using UnityEngine;
using SilkHeartContainerInfo = ItemChanger.Silksong.Containers.SilkHeartContainer.SilkHeartContainerInfo;
using SilkHeartControlInfo = ItemChanger.Silksong.Containers.SilkHeartContainer.SilkHeartControlInfo;

namespace ItemChanger.Silksong.Items;

public class SilkHeartItem : Item, ICustomFlingItem
{
    public override string GetPreferredContainer() => ContainerNames.SilkHeart;

    public override void GiveImmediate(GiveInfo info)
    {
        if (HeroController.SilentInstance != null)
            HeroController.SilentInstance.AddToMaxSilkRegen(1);
        else
            PlayerDataAccess.silkRegenMax++;

        EventRegister.SendEvent("HEART COLLECTED");
    }

    void ICustomFlingItem.FlingSelf(ContainerInfo containerInfo, Transform itemParent, bool fling)
    {
        ContainerInfo filteredInfo = ContainerInfo.FromPlacementAndItems(containerInfo.GiveInfo.Placement, [this], itemParent.gameObject.scene, ContainerNames.SilkHeart, containerInfo.GiveInfo.FlingType);
        SilkHeartControlInfo controlInfo = new()
        {
            FloatAndDrop = fling ? SilkHeartControlInfo.FloatAndDropParams.FromFling() : SilkHeartControlInfo.FloatAndDropParams.FromShiny(),
            FlashOnSpawn = fling
        };
        SilkHeartContainerInfo info = new(filteredInfo, controlInfo);

        GameObject obj = SilkHeartContainer.Instance.GetNewContainer(info);
        SilkHeartContainer.Instance.ApplyTargetContext(obj, itemParent.gameObject, Vector3.zero);
        obj.SetActive(true);
    }
}
