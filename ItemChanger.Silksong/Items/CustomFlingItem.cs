using ItemChanger.Containers;
using UnityEngine;

namespace ItemChanger.Silksong.Items;

public interface ICustomFlingItem
{
    /// <summary>
    /// Spawn a container for this item when flung from somewhere, like a chest, or a breakable, or an enemy.
    /// </summary>
    void FlingSelf(ContainerInfo containerInfo, Transform itemParent, bool fling);
}
