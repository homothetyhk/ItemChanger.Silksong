using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;

namespace ItemChangerTesting.ShinyTests;

internal class BeastShardsTest : AbstractShinyPlacementTest<BeastShardsTest>
{
    protected override string MenuName => "Beast Shards";

    protected override string MenuDescription => "Test items placed at Beast Shard locations.";

    protected override int Revision => 2026113000;

    protected override IReadOnlyList<(StartDef StartDef, IReadOnlyList<string> LocationNames)> LocationTests =>
    [
        (new CoordinateStartDef { SceneName = SceneNames.Coral_36, X = 26, Y = 48, RespawnFacingRight = false }, [LocationNames.Beast_Shard__Blasted_Steps_Statue]),
        (new CoordinateStartDef { SceneName = SceneNames.Crawl_04, X = 87.5f, Y = 4, RespawnFacingRight = false }, [LocationNames.Beast_Shard__Craggler]),
        (new CoordinateStartDef { SceneName = SceneNames.Dock_11, X = 97, Y = 8, RespawnFacingRight = true }, [LocationNames.Beast_Shard__Deep_Docks_Diving_Bell]),
        (new CoordinateStartDef { SceneName = SceneNames.Tut_01, X = 95, Y = 17, RespawnFacingRight = true }, [LocationNames.Beast_Shard__Marrowmaw]),
        (new CoordinateStartDef { SceneName = SceneNames.Arborium_02, X = 124, Y = 8, RespawnFacingRight = false }, [LocationNames.Beast_Shard__Rhinogrund_Memorium]),
        (new CoordinateStartDef { SceneName = SceneNames.Bone_East_10_Church, X = 156, Y = 11, RespawnFacingRight = false }, [LocationNames.Beast_Shard__Rhinogrund_Pilgrims_Rest])
    ];
}
