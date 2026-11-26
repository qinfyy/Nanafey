// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ItemComposeConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ItemComposeConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ItemComposeConfigExcel : ExcelTableBase<ItemComposeConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ItemComposeConfig.json")]
// public partial class ItemComposeConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int ItemID { get; set; }
//     public int CoinCost { get; set; }
//     public List<MaterialItem> MaterialCost { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ItemComposeConfigData[ID] = this;
//     }
// }
//
// public partial class MaterialItem
// {
//     public int ItemID { get; set; }
//     public int ItemNum { get; set; }
// }
