using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;
using System;
using System.Collections.Generic;
using System.Text;

namespace ItemChangerTesting.ShinyTests;

internal class MoorwingAltLocTest : AbstractShinyPlacementTest<MoorwingTest>
{
    protected override string MenuName => "Moorwing Alt Loc";

    protected override string MenuDescription => "Test the Moorwing location in Greymoor_05.";

    protected override int Revision => 2026113000;

    protected override void OnEnterGame()
    {
        base.OnEnterGame();

        // Necessary to make Moorwing spawn in his altLoc.
        PlayerDataAccess.visitedBellhart = true;
        PlayerDataAccess.visitedCitadel = true;
        PlayerDataAccess.allowVampireGnatInAltLoc = true;
    }

    protected override IReadOnlyList<(StartDef StartDef, IReadOnlyList<string> LocationNames)> LocationTests => [
        (new CoordinateStartDef { SceneName = SceneNames.Greymoor_05, X = 74.5f, Y = 6, RespawnFacingRight = false }, [LocationNames.Beast_Shard__Moorwing])
    ];
}
