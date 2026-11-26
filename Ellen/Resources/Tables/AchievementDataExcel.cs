// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/AchievementData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "EJNFPEFGMLA", Verified = true, UnavailableReason = "")]
public sealed class AchievementDataExcel : ExcelTableBase<AchievementDataRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AchievementData.json")]
// public partial class AchievementDataExcel : ExcelResource
// {
//     public int QuestID { get; set; }
//     public int AchievementID { get; set; }
//
//     public override int GetId()
//     {
//         return AchievementID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.AchievementDataData.TryAdd(AchievementID, this);
//     }
// }
