// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengeTargetConfig.bytes",
    "BakedConfig/ExcelOutput/ChallengeStoryTargetConfig.bytes",
    "BakedConfig/ExcelOutput/ChallengeBossTargetConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "GBPODLFHCBI", Verified = true, UnavailableReason = "")]
public sealed class ChallengeTargetExcel : ExcelTableBase<ChallengeTargetConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengeTargetConfig.json,ChallengeStoryTargetConfig.json,ChallengeBossTargetConfig.json", true)]
// public partial class ChallengeTargetExcel : ExcelResource
// {
//     public enum ChallengeType
//     {
//         None,
//         ROUNDS,
//         DEAD_AVATAR,
//         KILL_MONSTER,
//         AVATAR_BASE_TYPE_MORE,
//         AVATAR_BASE_TYPE_LESS,
//         ROUNDS_LEFT,
//         TOTAL_SCORE
//     }
//
//     public int ID { get; set; }
//     public ChallengeType ChallengeTargetType { get; set; }
//     public int ChallengeTargetParam1 { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ChallengeTargetData[ID] = this;
//     }
// }
