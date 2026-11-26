// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/EquipmentPromotionConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.EquipmentPromotionExcelTable", Verified = true, UnavailableReason = "")]
public sealed class EquipmentPromotionConfigExcel : ExcelTableBase<EquipmentPromotionRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("EquipmentPromotionConfig.json")]
// public partial class EquipmentPromotionConfigExcel : ExcelResource
// {
//     public int EquipmentID { get; set; }
//     public int Promotion { get; set; }
//     public int MaxLevel { get; set; }
//     public int WorldLevelRequire { get; set; }
//     public List<ItemParam> PromotionCostList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return EquipmentID * 10 + Promotion;
//     }
//
//     public override void Loaded()
//     {
//         GameData.EquipmentPromotionConfigData.Add(GetId(), this);
//     }
//
//     public partial class ItemParam
//     {
//         public int ItemID;
//         public int ItemNum;
//     }
// }
