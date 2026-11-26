// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengeMazeRewardLine.bytes",
    "BakedConfig/ExcelOutput/ChallengeStoryRewardLine.bytes",
    "BakedConfig/ExcelOutput/ChallengeBossRewardLine.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "BJENMBMPHEN", Verified = true, UnavailableReason = "")]
public sealed class ChallengeRewardExcel : ExcelTableBase<ChallengeMazeRewardLineRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengeMazeRewardLine.json,ChallengeStoryRewardLine.json,ChallengeBossRewardLine.json", true)]
// public partial class ChallengeRewardExcel : ExcelResource
// {
//     public int GroupID { get; set; }
//     public int StarCount { get; set; }
//     public int RewardID { get; set; }
//
//     public override int GetId()
//     {
//         return (GroupID << 16) + StarCount;
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.ChallengeRewardData.ContainsKey(GroupID))
//             GameData.ChallengeRewardData[GroupID] = new List<ChallengeRewardExcel>();
//         GameData.ChallengeRewardData[GroupID].Add(this);
//     }
// }
