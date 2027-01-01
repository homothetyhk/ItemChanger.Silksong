using System.Diagnostics.CodeAnalysis;
using Benchwarp.Benches;
using Newtonsoft.Json;

namespace ItemChanger.Silksong.StartDefs;

public class BenchwarpStartDef : StartDef
{
    public required BenchData BenchData { get; init; }

    public BenchwarpStartDef() { }

    [SetsRequiredMembers]
    [JsonConstructor]
    public BenchwarpStartDef(BenchData benchData)
    {
        BenchData = benchData;
    }

    public override RespawnInfo GetRespawnInfo() => BenchData.RespawnInfo.GetRespawnInfo();
}
