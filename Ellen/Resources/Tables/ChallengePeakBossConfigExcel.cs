// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengePeakBossConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "BLDEOEECPOC", Verified = true, UnavailableReason = "")]
public sealed class ChallengePeakBossConfigExcel : ExcelTableBase<ChallengePeakBossConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengePeakBossConfig.json")]
// public partial class ChallengePeakBossConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int HardTarget { get; set; }
//     public int ColorMedalTarget { get; set; }
//     public List<int> HardEventIDList { get; set; } = [];
//     public List<int> HardTagList { get; set; } = [];
//     public List<int> BuffList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ChallengePeakBossConfigData.TryAdd(ID, this);
//     }
//
//     public override void AfterAllDone()
//     {
//         GameData.ChallengePeakConfigData[ID].BossExcel = this;
//     }
// }
