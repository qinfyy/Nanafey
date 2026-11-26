// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RelicExpItem.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.RelicExpItemExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RelicExpItemExcel : ExcelTableBase<RelicExpItemRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RelicExpItem.json")]
// public partial class RelicExpItemExcel : ExcelResource
// {
//     public int ItemID { get; set; }
//     public int ExpProvide { get; set; }
//     public int CoinCost { get; set; }
//
//     public override int GetId()
//     {
//         return ItemID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RelicExpItemData[ItemID] = this;
//     }
// }
