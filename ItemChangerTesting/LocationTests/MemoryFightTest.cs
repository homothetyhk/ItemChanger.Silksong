using Benchwarp.Doors;
using ItemChanger.Items;
using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.RawData;
using ItemChanger.Silksong.StartDefs;
using PrepatcherPlugin;

namespace ItemChangerTesting.LocationTests;

internal abstract class MemoryFightTest : Test
{
    protected abstract string MenuName { get; }
    protected abstract string MenuDescription { get; }
    protected abstract int Revision { get; }

    public sealed override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = MenuName,
        MenuDescription = MenuDescription,
        Revision = Revision
    };

    protected abstract CoordinateStartDef StartDef { get; }
    protected abstract string LocationName { get; }
    protected abstract Item HeartItem { get; }
    protected abstract RoomData Room { get; }
    protected abstract DoorData Door { get; }

    protected abstract void KillBoss();

    public override void Setup(TestArgs args)
    {
        StartAt(StartDef);
        HeartItem.GiveImmediate(new());
        Profile.AddPlacement(Finder.GetLocation(LocationName)!.Wrap().Add(Finder.GetItem(ItemNames.Surgeon_s_Key)!, RosariesItem.MakeRosariesItem(123)));
    }

    public override IEnumerable<(string, Action)> TestMethods()
    {
        yield return ("Learn Elegy", () => DoLearnElegy());
        yield return ("Kill Boss", DoKillBoss);
        yield return ("Learn Elegy & Kill Boss", () =>
        {
            DoLearnElegy(warp: false);
            DoKillBoss();
        });
    }

    private void DoLearnElegy(bool warp = true)
    {
        PlayerDataAccess.silkRegenMax = 3;
        PlayerDataAccess.hasNeedolin = true;
        PlayerDataAccess.hasNeedolinMemoryPowerup = true;
        if (warp)
            Benchwarp.ChangeScene.WarpToDoor(Room, Door);
    }

    private void DoKillBoss()
    {
        KillBoss();
        Benchwarp.ChangeScene.WarpToDoor(Room, Door);
    }
}
