// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/TrainPartyStepConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "INACMPCNHCD", Verified = true, UnavailableReason = "")]
public sealed class TrainPartyStepConfigExcel : ExcelTableBase<TrainPartyStepConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("TrainPartyStepConfig.json")]
// public partial class TrainPartyStepConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int CoinCost { get; set; }
//     public int GroupID { get; set; }
//     public int SortID { get; set; }
//     public List<int> StaticPropIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.TrainPartyStepConfigData.Add(ID, this);
//     }
// }
