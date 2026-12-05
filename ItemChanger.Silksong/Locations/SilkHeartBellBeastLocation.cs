using Benchwarp.Data;
using ItemChanger.Extensions;
using ItemChanger.Locations;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Locations;

public class SilkHeartBellBeastLocation : ObjectLocation
{
    protected override void DoLoad()
    {
        base.DoLoad();
        Using(new SceneEditGroup { { SceneNames.Bone_05, ModifyReturnSilkHeart } });
    }

    // Bone_05 uses a different Silk Heart object for returning from the memory, as opposed to entering it. Modify that too.
    private void ModifyReturnSilkHeart(Scene scene)
    {
        GameObject alt = scene.FindGameObject("Silk Heart")!;

        GetContainer(scene, out var container, out var info);
        container.ModifyContainerInPlace(alt, info);
    }
}
