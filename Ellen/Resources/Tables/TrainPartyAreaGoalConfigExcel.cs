// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/TrainPartyAreaGoalConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "MPFHPEFIPFH", Verified = true, UnavailableReason = "")]
public sealed class TrainPartyAreaGoalConfigExcel : ExcelTableBase<TrainPartyAreaGoalConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("TrainPartyAreaGoalConfig.json")]
// public partial class TrainPartyAreaGoalConfigExcel : ExcelResource
// {
//     public int AreaID { get; set; }
//     public int ID { get; set; }
//     public List<int> StepGroupList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.TrainPartyAreaGoalConfigData.Add(ID, this);
//     }
// }
