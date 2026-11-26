// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengeGroupConfig.bytes",
    "BakedConfig/ExcelOutput/ChallengeStoryGroupConfig.bytes",
    "BakedConfig/ExcelOutput/ChallengeBossGroupConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ChallengeGroupConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ChallengeGroupExcel : ExcelTableBase<ChallengeGroupConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengeGroupConfig.json,ChallengeStoryGroupConfig.json,ChallengeBossGroupConfig.json",
//     true)]
// public partial class ChallengeGroupExcel : ExcelResource
// {
//     public int GroupID { get; set; }
//     public int RewardLineGroupID { get; set; }
//     public int SchduleID { get; set; }
//
//     public override int GetId()
//     {
//         return GroupID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ChallengeGroupData[GroupID] = this;
//     }
// }
