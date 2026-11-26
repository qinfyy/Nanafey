// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/RelicConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.RelicConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RelicConfigExcel : ExcelTableBase<RelicConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Ellen.Enums.Item;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RelicConfig.json")]
// public partial class RelicConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int SetID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RelicTypeEnum Type { get; set; }
//
//     public int MainAffixGroup { get; set; }
//     public int SubAffixGroup { get; set; }
//     public int MaxLevel { get; set; }
//     public int ExpType { get; set; }
//
//     public int ExpProvide { get; set; }
//     public int CoinCost { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RarityEnum Rarity { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RelicConfigData[ID] = this;
//     }
// }
