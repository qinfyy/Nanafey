// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/QuestData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.QuestDataExcelTable", Verified = true, UnavailableReason = "")]
public sealed class QuestDataExcel : ExcelTableBase<QuestDataRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Quest;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("QuestData.json")]
// public partial class QuestDataExcel : ExcelResource
// {
//     public int QuestID { get; set; }
//     public int QuestType { get; set; }
//     public HashName QuestTitle { get; set; } = new();
//     public int RewardID { get; set; }
//     public int FinishWayID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public QuestUnlockTypeEnum UnlockType { get; set; }
//
//     public List<int> UnlockParamList { get; set; } = [];
//
//
//     public override int GetId()
//     {
//         return QuestID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.QuestDataData.Add(QuestID, this);
//     }
// }
