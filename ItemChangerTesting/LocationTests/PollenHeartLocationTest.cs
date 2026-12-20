using Benchwarp.Data;
using Benchwarp.Doors;
using ItemChanger.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class PollenHeartLocationTest : MemoryFightTest
{
    protected override string MenuName => "Pollen Heart Location";

    protected override string MenuDescription => "Test items at the Pollen Heart location.";

    protected override int Revision => 2026120500;

    protected override CoordinateStartDef StartDef => new() { SceneName = SceneNames.Shellwood_11b, X = 22.5f, Y = 149, RespawnFacingRight = false };

    protected override string LocationName => LocationNames.Pollen_Heart;

    protected override Item HeartItem => BaseItemList.Pollen_Heart;

    protected override RoomData Room => BaseRoomList.Shellwood_11b;

    protected override DoorData Door => BaseGateList.Shellwood_11b__door_wakeOnGround;

    protected override void KillBoss() => PlayerDataAccess.defeatedFlowerQueen = true;
}
