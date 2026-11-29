using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.StartDefs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ItemChangerTesting.ShinyTests;

internal class CraftmetalTest : AbstractShinyPlacementTest<CraftmetalTest>
{
    protected override string MenuName => "Craftmetal";

    protected override string MenuDescription => "Test Craftmetal locations.";

    protected override int Revision => 2026112900;

    protected override void OnEnterGame()
    {
        base.OnEnterGame();

        new SDBool(SceneNames.Bone_07, "explode_wall").Value = true;
        new SDBool(SceneNames.Bone_07, "explode_wall (3)").Value = true;
    }

    protected override IReadOnlyList<(StartDef StartDef, IReadOnlyList<string> LocationNames)> LocationTests =>
        [
            (new CoordinateStartDef { SceneName = SceneNames.Coral_32, X = 79, Y = 9, RespawnFacingRight = false }, [LocationNames.Craftmetal__Blasted_Steps]),
            (new CoordinateStartDef { SceneName = SceneNames.Dock_03, X = 13.5f, Y = 82, RespawnFacingRight = false }, [LocationNames.Craftmetal__Deep_Docks]),
            (new CoordinateStartDef { SceneName = SceneNames.Aqueduct_05, X = 321.5f, Y = 17, RespawnFacingRight = true }, [LocationNames.Craftmetal__Putrified_Ducts]),
            (new CoordinateStartDef { SceneName = SceneNames.Bone_07, X = 33.5f, Y = 5, RespawnFacingRight = true }, [LocationNames.Craftmetal__The_Marrow]),
            (new CoordinateStartDef { SceneName = SceneNames.Under_19b, X = 15.5f, Y = 7, RespawnFacingRight = false }, [LocationNames.Craftmetal__Underworks]),
            (new CoordinateStartDef { SceneName = SceneNames.Wisp_05, X = 38, Y = 58, RespawnFacingRight = true }, [LocationNames.Craftmetal__Wisp_Thicket])
        ];
}
