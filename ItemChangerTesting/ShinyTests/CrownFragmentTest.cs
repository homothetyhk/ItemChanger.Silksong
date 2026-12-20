using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;

namespace ItemChangerTesting.ShinyTests;

internal class CrownFragmentTest : AbstractShinyPlacementTest<CrownFragmentTest>
{
    protected override string MenuName => "Crown Fragment";

    protected override string MenuDescription => "Tests the Crown Fragment drop from Skull Tyrant.";

    protected override int Revision => 2026113000;

    protected override IReadOnlyList<(StartDef StartDef, IReadOnlyList<string> LocationNames)> LocationTests => [
        (new CoordinateStartDef { SceneName = SceneNames.Bone_15, X = 88.5f, Y = 15, RespawnFacingRight = true }, [LocationNames.Crown_Fragment])
    ];
}
