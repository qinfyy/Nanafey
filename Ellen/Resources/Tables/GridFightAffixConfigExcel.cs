// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightAffixConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "GBPJODPFFJD", Verified = true, UnavailableReason = "")]
public sealed class GridFightAffixConfigExcel : ExcelTableBase<GridFightAffixConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightAffixConfig.json")]
// public partial class GridFightAffixConfigExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public List<uint> RuleParamList { get; set; } = [];
//     public List<GridFightRatioValue> EffectParamList { get; set; } = [];
//     [JsonConverter(typeof(StringEnumConverter))] public GridFightAffixRuleEnum AffixRule { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightAffixConfigData.TryAdd(ID, this);
//     }
// }
