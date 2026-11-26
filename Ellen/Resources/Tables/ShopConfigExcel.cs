// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ShopConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ShopConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ShopConfigExcel : ExcelTableBase<ShopConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ShopConfig.json")]
// public partial class ShopConfigExcel : ExcelResource
// {
//     public int ShopID { get; set; }
//     public int ShopType { get; set; }
//
//     public List<ShopGoodsConfigExcel> Goods { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ShopID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ShopConfigData.Add(GetId(), this);
//     }
// }
