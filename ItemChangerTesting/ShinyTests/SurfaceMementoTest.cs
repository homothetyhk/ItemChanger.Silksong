using Benchwarp.Data;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.ShinyTests;

internal class MementosTest : AbstractShinyPlacementTest<MementosTest>
{
    protected override string MenuName => "Shiny Mementos";

    protected override string MenuDescription => "Tests items replacing various shiny Mementos locations.";

    protected override int Revision => 2026112000;

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        PlayerDataAccess.hasNeedolin = true;
        PlayerDataAccess.silkRegenMax = 3;
        BaseItemList.Grey_Memento.GiveImmediate(new());
        BaseItemList.Surface_Memento.GiveImmediate(new());
    }

    protected override IReadOnlyList<(StartDef StartDef, IReadOnlyList<string> LocationNames)> LocationTests =>
    [
        (new CoordinateStartDef { SceneName = SceneNames.Coral_39, X = 130.5f, Y = 8, RespawnFacingRight = false }, [LocationNames.Grey_Memento]),
        (new CoordinateStartDef { SceneName = SceneNames.Abandoned_town, X = 348, Y = 8.5f, RespawnFacingRight = true }, [LocationNames.Surface_Memento])
    ];
}
