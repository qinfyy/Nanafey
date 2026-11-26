// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/StoryLine.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "JILCGFLLKBC", Verified = true, UnavailableReason = "")]
public sealed class StoryLineExcel : ExcelTableBase<StoryLineConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Mission;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("StoryLine.json")]
// public partial class StoryLineExcel : ExcelResource
// {
//     public int StoryLineID { get; set; }
//     public StoryLineCondition BeginCondition { get; set; } = new();
//     public StoryLineCondition EndCondition { get; set; } = new();
//     public int InitEntranceID { get; set; }
//     public int InitGroupID { get; set; }
//     public int InitAnchorID { get; set; }
//
//     public override int GetId()
//     {
//         return StoryLineID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.StoryLineData[StoryLineID] = this;
//     }
// }
//
// public partial class StoryLineCondition
// {
//     [JsonConverter(typeof(StringEnumConverter))]
//     public StoryLineConditionTypeEnum Type { get; set; } = new();
//
//     public int Param { get; set; }
// }
