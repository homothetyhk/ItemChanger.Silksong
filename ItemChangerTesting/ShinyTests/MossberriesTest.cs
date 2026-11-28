using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.ShinyTests;

internal class MossberriesTest : AbstractShinyPlacementTest<MossberriesTest>
{
    protected override string MenuName => "Mossberries";

    protected override string MenuDescription => "Test placing items at Mossberry locations.";

    protected override int Revision => 2026112800;

    protected override void OnEnterGame()
    {
        base.OnEnterGame();

        PlayerDataAccess.bonegraveAspidBerryCollected = true;
        PlayerDataAccess.bonetownAspidBerryCollected = true;
        PlayerDataAccess.mosstownAspidBerryCollected = true;
        new SDBool(SceneNames.Arborium_04, "moss_berry_fruit").Value = true;
        new SDBool(SceneNames.Tut_01b, "moss_berry_fruit").Value = true;
        new SDBool(SceneNames.Tut_02, "moss_berry_fruit").Value = true;
        new SDBool(SceneNames.Weave_03, "moss_berry_fruit").Value = true;
    }

    protected override IReadOnlyList<(StartDef StartDef, IReadOnlyList<string> LocationNames)> LocationTests =>
    [
        (new CoordinateStartDef { SceneName = SceneNames.Bonegrave, X = 253, Y = 39.5f, RespawnFacingRight = false }, [LocationNames.Mossberry__Bone_Bottom_Above_Bonegrave]),
        (new CoordinateStartDef { SceneName = SceneNames.Bonetown, X = 276.5f, Y = 58.5f, RespawnFacingRight = false }, [LocationNames.Mossberry__Bone_Bottom_Above_Town]),
        (new CoordinateStartDef { SceneName = SceneNames.Bone_05b, X = 72.5f, Y = 20, RespawnFacingRight = false }, [LocationNames.Mossberry__Bone_Bottom_Moss_Druid]),
        (new CoordinateStartDef { SceneName = SceneNames.Arborium_04, X = 71.5f, Y = 9, RespawnFacingRight = false }, [LocationNames.Mossberry__Memorium]),
        (new CoordinateStartDef { SceneName = SceneNames.Tut_01b, X = 83, Y = 84, RespawnFacingRight = true }, [LocationNames.Mossberry__Moss_Grotto_Northeast]),
        (new CoordinateStartDef { SceneName = SceneNames.Tut_02, X = 141.5f, Y = 50, RespawnFacingRight = false }, [LocationNames.Mossberry__Moss_Grotto_West]),
        (new CoordinateStartDef { SceneName = SceneNames.Weave_03, X = 160.5f, Y = 28, RespawnFacingRight = true }, [LocationNames.Mossberry__Weavenest_Atla])
    ];
}
