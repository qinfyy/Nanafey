// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengePeakReward.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "KLIBEEEMILI", Verified = true, UnavailableReason = "")]
public sealed class ChallengePeakRewardExcel : ExcelTableBase<ChallengePeakRewardRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengePeakReward.json", true)]
// public partial class ChallengePeakRewardExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int RewardGroupID { get; set; }
//     public string RewardType { get; set; } = string.Empty;
//     public int TypeValue { get; set; }
//     public int RewardID { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.ChallengePeakRewardData.ContainsKey(RewardGroupID))
//             GameData.ChallengePeakRewardData[RewardGroupID] = new List<ChallengePeakRewardExcel>();
//         GameData.ChallengePeakRewardData[RewardGroupID].Add(this);
//     }
// }
