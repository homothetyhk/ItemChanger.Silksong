using Benchwarp.Data;
using Benchwarp.Doors;
using ItemChanger.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class HuntersHeartLocationTest : MemoryFightTest
{
    protected override string MenuName => "Hunter's Heart Location";

    protected override string MenuDescription => "Test items at the Hunter's Heart location.";

    protected override int Revision => 2026120500;

    protected override CoordinateStartDef StartDef => new() { SceneName = SceneNames.Ant_Queen, X = 23, Y = 22, RespawnFacingRight = true };

    protected override string LocationName => LocationNames.Hunter_s_Heart;

    protected override Item HeartItem => BaseItemList.Hunter_s_Heart;

    protected override RoomData Room => BaseRoomList.Ant_Queen;

    protected override DoorData Door => BaseGateList.Ant_Queen__door_wakeOnGround;

    protected override void KillBoss() => PlayerDataAccess.defeatedAntQueen = true;
}
