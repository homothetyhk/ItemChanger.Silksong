using Benchwarp.Data;
using ItemChanger;
using ItemChanger.Locations;
using ItemChanger.Silksong.Modules.CustomSkills;
using ItemChanger.Silksong.RawData;

namespace ItemChangerTesting.ModuleTests;

internal class GroundedSprintTest : Test
{
    public override TestMetadata GetMetadata() => new()
    {
        Folder = TestFolder.ModuleTests,
        MenuName = "Grounded Sprint",
        MenuDescription = "Tests Grounded Sprint alongside Swift Step and Split Swift Step.",
        Revision = 2026123100
    };

    public override void Setup(TestArgs args)
    {
        StartNear(SceneNames.Tut_02, PrimitiveGateNames.right1);
        Profile.AddPlacement(new CoordinateLocation
        {
            Name = "GroundedSprint",
            SceneName = SceneNames.Tut_02,
            X = 133.6f,
            Y = 31.57f,
            FlingType = ItemChanger.Enums.FlingType.Everywhere,
            Managed = false,
        }.Wrap().Add(Finder.GetItem(ItemNames.Grounded_Sprint)!));
        Profile.AddPlacement(new CoordinateLocation
        {
            Name = "SwiftStep",
            SceneName = SceneNames.Tut_02,
            X = 136.6f,
            Y = 31.57f,
            FlingType = ItemChanger.Enums.FlingType.Everywhere,
            Managed = false,
        }.Wrap().Add(Finder.GetItem(ItemNames.Swift_Step)!));
    }

    public override IEnumerable<(string, Action)> TestMethods() =>
    [
        ("Grant Left Swift Step", () => SetSplitDash(left: true)),
        ("Revoke Left Swift Step", () => SetSplitDash(left: false)),
        ("Grant Right Swift Step", () => SetSplitDash(right: true)),
        ("Revoke Right Swift Step", () => SetSplitDash(right: false)),
    ];

    private static void SetSplitDash(bool? left = null, bool? right = null)
    {
        SplitSwiftStep? split = ItemChangerHost.Singleton.ActiveProfile?.Modules.GetOrAdd<SplitSwiftStep>();
        if (split == null) return;
        if (left.HasValue) split.hasDashLeft = left.Value;
        if (right.HasValue) split.hasDashRight = right.Value;
    }
}
