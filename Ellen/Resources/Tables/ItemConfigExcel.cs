// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ItemConfig.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatar.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarLD.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarTest.bytes",
    "BakedConfig/ExcelOutput/ItemConfigEquipment.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarRank.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarRankLD.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarTestRank.bytes",
    "BakedConfig/ExcelOutput/ItemConfigRelic.bytes",
    "BakedConfig/ExcelOutput/ItemPlayerCard.bytes",
    "BakedConfig/ExcelOutput/ItemConfigDisk.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarPlayerIcon.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarPlayerIcLD.bytes",
    "BakedConfig/ExcelOutput/ItemConfigBook.bytes",
    "BakedConfig/ExcelOutput/ItemConfigAvatarSkin.bytes",
    "BakedConfig/ExcelOutput/ActivityItemConfigAvatar.bytes",
    "BakedConfig/ExcelOutput/ActivityItemConfigAvatarLD.bytes",
    "BakedConfig/ExcelOutput/ItemConfigPlayerRoomDynamic.bytes",
    "BakedConfig/ExcelOutput/ItemConfigLD.bytes",
    "BakedConfig/ExcelOutput/ItemConfigBadge.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.ItemExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ItemConfigExcel : ExcelTableBase<ItemRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Item;
// using Ellen.Util;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ItemConfig.json,ItemConfigAvatar.json,ItemConfigAvatarLD.json," +
//                 "ItemConfigAvatarPlayerIcon.json,ItemConfigAvatarPlayerIcLD.json," +
//                 "ItemConfigAvatarRank.json,ItemConfigAvatarRankLD.json," +
//                 "ItemConfigBook.json,ItemConfigDisk.json," +
//                 "ItemConfigEquipment.json,ItemConfigRelic.json,ItemPlayerCard.json," +
//                 "ItemConfigTrainDynamic.json,ItemConfigAvatarSkin.json", true)]
// public partial class ItemConfigExcel : ExcelResource
// {
//     // General item data
//     public int ID { get; set; }
//     public HashName ItemName { get; set; } = new();
//
//     [JsonConverter(typeof(SafeStringEnumConverter<ItemMainTypeEnum>))]
//     public ItemMainTypeEnum ItemMainType { get; set; } = ItemMainTypeEnum.Unknown;
//
//     [JsonConverter(typeof(SafeStringEnumConverter<ItemSubTypeEnum>))]
//     public ItemSubTypeEnum ItemSubType { get; set; } = ItemSubTypeEnum.Unknown;
//
//     [JsonConverter(typeof(SafeStringEnumConverter<ItemRarityEnum>))]
//     public ItemRarityEnum Rarity { get; set; } = ItemRarityEnum.Unknown;
//
//     public int PileLimit { get; set; }
//     public int PurposeType { get; set; }
//
//     public int UseDataID { get; set; }
//
//     [JsonConverter(typeof(SafeStringEnumConverter<ItemUseMethodEnum>))]
//     public ItemUseMethodEnum UseMethod { get; set; }
//
//     public List<MappingInfoItem> ReturnItemIDList { get; set; } = [];
//
//     [JsonIgnore] public int Exp { get; set; }
//
//     [JsonIgnore] public string? Name { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ItemConfigData[ID] = this;
//     }
// }
