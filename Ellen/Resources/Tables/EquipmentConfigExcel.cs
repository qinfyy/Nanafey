// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/EquipmentConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.EquipmentExcelTable", Verified = true, UnavailableReason = "")]
public sealed class EquipmentConfigExcel : ExcelTableBase<EquipmentRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Item;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("EquipmentConfig.json")]
// public partial class EquipmentConfigExcel : ExcelResource
// {
//     public int EquipmentID { get; set; }
//     public bool Release { get; set; }
//     public int ExpType { get; set; }
//     public int MaxPromotion { get; set; } = 0;
//     public int MaxRank { get; set; } = 0;
//     public int ExpProvide { get; set; }
//     public int CoinCost { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RarityEnum Rarity { get; set; } = 0;
//
//     public override int GetId()
//     {
//         return EquipmentID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.EquipmentConfigData.Add(EquipmentID, this);
//     }
// }
