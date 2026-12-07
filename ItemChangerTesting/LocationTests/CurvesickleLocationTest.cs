using Benchwarp.Data;
using ItemChanger.Locations;
using ItemChanger.Silksong.RawData;

namespace ItemChangerTesting.LocationTests;

internal class CurvesickleLocationTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.LocationTests,
        MenuName = "Curvesickle Location",
        MenuDescription = "Tests Curvesickle item progression and location handling.",
        Revision = 2026112900
    };

    protected override void OnEnterGame()
    {
        base.OnEnterGame();
        StartAct3();
    }

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Bone_East_22, PrimitiveGateNames.left1);

        // No matter which order these are picked up in, they should resolve as "Curveclaw", "Curvesickle", "Curvesickle (dupe)"
        for (int x = 10; x <= 20; x += 5)
        {
            Profile.AddPlacement(new CoordinateLocation
            {
                Name = $"X{x}",
                SceneName = SceneNames.Bone_East_22,
                Managed = false,
                X = x,
                Y = 6
            }.Wrap().Add(Finder.GetItem(x == 10 ? ItemNames.Curveclaw : ItemNames.Curvesickle)!));
        }
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Curvesickle)!.Wrap().Add(Finder.GetItem(ItemNames.Surgeon_s_Key)!));
    }
}
