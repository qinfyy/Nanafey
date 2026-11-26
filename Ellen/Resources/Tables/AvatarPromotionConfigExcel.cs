// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/AvatarPromotionConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarPromotionConfigLD.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarTestPromotionConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarPromotionConfigTrial.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityAvatarPromotion.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityAvatarPromotionLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.AvatarPromotionExcelTable", Verified = true, UnavailableReason = "")]
public sealed class AvatarPromotionConfigExcel : ExcelTableBase<AvatarPromotionRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AvatarPromotionConfig.json,AvatarPromotionConfigLD.json", true)]
// public partial class AvatarPromotionConfigExcel : ExcelResource
// {
//     public int AvatarID { get; set; }
//     public int Promotion { get; set; }
//     public int MaxLevel { get; set; }
//     public int PlayerLevelRequire { get; set; }
//     public int WorldLevelRequire { get; set; }
//     public List<ItemParam> PromotionCostList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return AvatarID * 10 + Promotion;
//     }
//
//     public override void Loaded()
//     {
//         GameData.AvatarPromotionConfigData.TryAdd(GetId(), this);
//     }
//
//     public partial class ItemParam
//     {
//         public int ItemID;
//         public int ItemNum;
//     }
// }
