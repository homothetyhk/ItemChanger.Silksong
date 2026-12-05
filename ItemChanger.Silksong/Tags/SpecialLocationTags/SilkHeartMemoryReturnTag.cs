using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger.Containers;
using ItemChanger.Extensions;
using ItemChanger.Locations;
using ItemChanger.Placements;
using ItemChanger.Silksong.Containers;
using ItemChanger.Silksong.Extensions;
using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;
using Silksong.FsmUtil;
using UnityEngine.SceneManagement;

namespace ItemChanger.Silksong.Tags.SpecialLocationTags;

[LocationTag]
public class SilkHeartMemoryReturnTag : Tag
{
    public required string SceneName { get; init; }

    public required string SilkHeartObjectName { get; init; }

    private Placement? _placement;

    protected override void DoLoad(TaggableObject parent)
    {
        _placement = (parent as Location)?.Placement;
        Using(new FsmEditGroup { { new(SceneName, "Silk Heart Memory Return", "Silk Heart Memory Return"), ModifySilkHeartMemoryReturn } });
        Using(new SceneEditGroup { { SceneName, ModifySilkHeart } });
    }

    protected override void DoUnload(TaggableObject parent) => _placement = null;

    private void ModifySilkHeartMemoryReturn(PlayMakerFSM fsm)
    {
        foreach (FsmState state in fsm.Fsm.States)
            state.Hasten(SilkHeartContainer.HastenFactor);

        // Don't hard-save.
        FsmState save = fsm.MustGetState("Save");
        save.GetFirstActionOfType<SetDeathRespawnMarker>()?.enabled = false;
        save.GetFirstActionOfType<SaveGame>()?.enabled = false;
    }

    private void ModifySilkHeart(Scene scene)
    {
        if (_placement == null)
            return;

        GameObject? silkHeart = scene.FindGameObject(SilkHeartObjectName);
        if (silkHeart == null)
            return;

        ContainerInfo info = ContainerInfo.FromPlacement(_placement, scene, ContainerNames.SilkHeart, Enums.FlingType.DirectDeposit);
        SilkHeartContainer.Instance.ModifyContainerInPlace(silkHeart, info);
    }
}
