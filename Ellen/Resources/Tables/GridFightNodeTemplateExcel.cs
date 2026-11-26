// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightNodeTemplate.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "NJJIBBDELBH", Verified = true, UnavailableReason = "")]
public sealed class GridFightNodeTemplateExcel : ExcelTableBase<GridFightNodeTemplateConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightNodeTemplate.json")]
// public partial class GridFightNodeTemplateExcel : ExcelResource
// {
//     public uint NodeTemplateID { get; set; }
//     public uint StageID { get; set; }
//     [JsonConverter(typeof(StringEnumConverter))] public GridFightNodeTypeEnum NodeType { get; set; }
//     public List<uint> ParamList { get; set; } = [];
//     public uint PenaltyBonusRuleID { get; set; }
//     public uint IsAugment { get; set; }
//     public uint BasicGoldRewardNum { get; set; }
//
//     public override int GetId()
//     {
//         return (int)NodeTemplateID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightNodeTemplateData.TryAdd(NodeTemplateID, this);
//     }
// }
