// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/TrainPartyPassengerConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "OAFJGBALLOP", Verified = true, UnavailableReason = "")]
public sealed class TrainPartyPassengerConfigExcel : ExcelTableBase<TrainPartyPassengerConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("TrainPartyPassengerConfig.json")]
// public partial class TrainPartyPassengerConfigExcel : ExcelResource
// {
//     public int PassengerID { get; set; }
//
//     public override int GetId()
//     {
//         return PassengerID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.TrainPartyPassengerConfigData.Add(PassengerID, this);
//     }
// }
