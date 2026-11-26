// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengePeakGroupConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "ILAHJIILILA", Verified = true, UnavailableReason = "")]
public sealed class ChallengePeakGroupConfigExcel : ExcelTableBase<ChallengePeakGroupConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengePeakGroupConfig.json")]
// public partial class ChallengePeakGroupConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int RewardGroupID { get; set; }
//     public int MapEntranceID { get; set; }
//     public int MapEntranceBoss { get; set; }
//     public int BossLevelID { get; set; }
//     public List<int> PreLevelIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ChallengePeakGroupConfigData.TryAdd(ID, this);
//     }
// }
