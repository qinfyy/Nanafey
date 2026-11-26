// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightStageRoute.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.GridFightStageRouteConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class GridFightStageRouteExcel : ExcelTableBase<GridFightStageRouteConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightStageRoute.json")]
// public partial class GridFightStageRouteExcel : ExcelResource
// {
//     public uint SectionID { get; set; }
//     public uint ChapterID { get; set; }
//     public uint ID { get; set; }
//     public uint StageID { get; set; }
//     public uint IsAugment { get; set; }
//     public uint NodeTemplateID { get; set; }
//     public uint BasicGoldRewardNum { get; set; }
//     public List<uint> PenaltyBonusRuleIDList { get; set; } = [];
//     public List<uint> ParamList { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightNodeTypeEnum NodeType { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightStageRouteData.TryAdd(ID, []);
//         GameData.GridFightStageRouteData[ID][ChapterID << 8 | SectionID] = this;
//     }
// }
