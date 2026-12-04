using Benchwarp.Data;
using Benchwarp.Doors;
using ItemChanger.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal class EncrustedHeartLocationTest : MemoryFightTest
{
    protected override string MenuName => "Encrusted Heart Location";

    protected override string MenuDescription => "Test items at the Encrusted Heart location.";

    protected override int Revision => 2026120400;

    protected override CoordinateStartDef StartDef => new() { SceneName = SceneNames.Coral_Tower_01, X = 84, Y = 8, RespawnFacingRight = false };

    protected override string LocationName => LocationNames.Encrusted_Heart;

    protected override Item HeartItem => BaseItemList.Encrusted_Heart;

    protected override RoomData Room => BaseRoomList.Coral_Tower_01;

    protected override DoorData Door => BaseGateList.Coral_Tower_01__door_wakeOnGround;

    protected override void KillBoss() => PlayerDataAccess.defeatedCoralKing = true;
}
