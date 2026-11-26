// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/FuncUnlockData.bytes",
    "BakedConfig/ExcelOutput/AtlasUnlockData.bytes",
    "BakedConfig/ExcelOutput/TarotWikiUnlockConditions.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.FuncUnlockConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class FuncUnlockDataExcel : ExcelTableBase<FuncUnlockConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Quest;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("FuncUnlockData.json")]
// public partial class FuncUnlockDataExcel : ExcelResource
// {
//     public int UnlockID { get; set; }
//     public List<FuncUnlockCondition> Conditions { get; set; } = [];
//
//     public override int GetId()
//     {
//         return UnlockID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.FuncUnlockDataData[UnlockID] = this;
//     }
// }
//
// public partial class FuncUnlockCondition
// {
//     [JsonConverter(typeof(StringEnumConverter))]
//     public ConditionTypeEnum Type { get; set; }
//
//     public string Param { get; set; } = string.Empty;
// }
