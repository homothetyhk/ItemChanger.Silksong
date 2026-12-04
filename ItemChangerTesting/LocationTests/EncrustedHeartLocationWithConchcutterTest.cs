using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.RawData;

namespace ItemChangerTesting.LocationTests;

// The memory scene fsm controls interaction between the Conchcutter pickup and the elegy triggers.
// Make sure our custom tag fixes this correctly if Conchcutter is randomized to not-a-shiny.
internal class EncrustedHeartLocationWithConchcutterTest : EncrustedHeartLocationTest
{
    protected override string MenuName => "Encrusted Heart + Conchcutter";

    protected override string MenuDescription => "Test the Encrusted Heart location when Conchcutter is also randomized.";

    public override void Setup(TestArgs args)
    {
        base.Setup(args);
        Profile.AddPlacement(Finder.GetLocation(LocationNames.Conchcutter)!.Wrap().Add(RosariesItem.MakeRosariesItem(77)));
    }
}
