using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;

namespace ItemChangerTesting.ShinyTests;

internal class MoorwingTest : AbstractShinyPlacementTest<MoorwingTest>
{
    protected override string MenuName => "Moorwing";

    protected override string MenuDescription => "Test the Moorwing location in Greymoor_08.";

    protected override int Revision => 2026113000;

    protected override IReadOnlyList<(StartDef StartDef, IReadOnlyList<string> LocationNames)> LocationTests => [
        (new CoordinateStartDef { SceneName = SceneNames.Greymoor_08, X = 86.5f, Y = 5, RespawnFacingRight = false }, [LocationNames.Beast_Shard__Moorwing])
    ];
}
