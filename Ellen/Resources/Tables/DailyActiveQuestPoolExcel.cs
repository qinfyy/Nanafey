// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/DailyActiveQuestPool.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "BNMPKAICKFJ", Verified = true, UnavailableReason = "")]
public sealed class DailyActiveQuestPoolExcel : ExcelTableBase<DailyActiveQuestPoolRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("DailyActiveQuestPool.json")]
// public partial class DailyActiveQuestPoolExcel : ExcelResource
// {
//     public int QuestID { get; set; }
//     public int Type { get; set; }
//
//     public override int GetId()
//     {
//         return QuestID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.DailyActiveQuestPoolData[QuestID] = this;
//     }
// }
