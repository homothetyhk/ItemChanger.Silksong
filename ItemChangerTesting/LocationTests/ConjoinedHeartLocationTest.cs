using Benchwarp.Data;
using Benchwarp.Doors;
using ItemChanger.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class ConjoinedHeartLocationTest : MemoryFightTest
{
    protected override string MenuName => "Conjoined Heart Location";

    protected override string MenuDescription => "Test items at the Conjoined Heart location.";

    protected override int Revision => 2026120400;

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        PlayerDataAccess.GreenPrinceLocation = GlobalEnums.GreenPrinceLocations.Clover;
    }

    protected override CoordinateStartDef StartDef => new() { SceneName = SceneNames.Clover_01, X = 105, Y = 9, RespawnFacingRight = true };

    protected override string LocationName => LocationNames.Conjoined_Heart;

    protected override Item HeartItem => BaseItemList.Conjoined_Heart;

    protected override RoomData Room => BaseRoomList.Clover_01;

    protected override DoorData Door => BaseGateList.Clover_01__door_wakeOnGround;

    protected override void KillBoss() => PlayerDataAccess.defeatedCloverDancers = true;
}
