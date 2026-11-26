// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RechargeGiftConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.RechargeGiftConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RechargeGiftConfigExcel : ExcelTableBase<RechargeGiftConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RechargeGiftConfig.json")]
// public partial class RechargeGiftConfigExcel : ExcelResource
// {
//     public int GiftType { get; set; }
//     public List<int> GiftIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return GiftType;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RechargeGiftConfigData.Add(GiftType, this);
//     }
// }
