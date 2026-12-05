using ItemChanger.Tags;
using ItemChanger.Tags.Constraints;

namespace ItemChanger.Silksong.Tags.SpecialLocationTags;

[LocationTag]
internal class KeepPilgrimsRestRhinoCagedTag : Tag
{
    protected override void DoLoad(TaggableObject parent) => PrepatcherPlugin.PlayerDataVariableEvents<bool>.OnGetVariable += OverridePDBools;

    protected override void DoUnload(TaggableObject parent) => PrepatcherPlugin.PlayerDataVariableEvents<bool>.OnGetVariable -= OverridePDBools;

    private bool OverridePDBools(PlayerData pd, string fieldName, bool current) => fieldName switch
    {
        nameof(PlayerData.didRhinoRuckus) => false,
        nameof(PlayerData.rhinoRampageCompleted) => false,
        nameof(PlayerData.rhinoRuckus) => false,
        _ => current
    };
}
