using ItemChanger.Modules;
using ItemChanger.Silksong.RawData;
using System.Diagnostics.CodeAnalysis;

namespace ItemChanger.Silksong.Modules;

[SingletonModule]
public class CurveclawProgressionModule : ProgressiveItemGroupModule
{
    public const string GROUP_ID = "CURVECLAW_PROGRESSION";

    [SetsRequiredMembers]
    public CurveclawProgressionModule()
    {
        GroupID = GROUP_ID;
        OrderedMemberList = [ItemNames.Curveclaw, ItemNames.Curvesickle];
        OrderedTransitivePredecessorsLookup = new Dictionary<string, List<string>>
        {
            [ItemNames.Curveclaw] = [],
            [ItemNames.Curvesickle] = [ItemNames.Curveclaw]
        };
    }
}
