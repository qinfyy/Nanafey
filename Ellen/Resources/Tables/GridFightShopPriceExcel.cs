// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightShopPrice.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "OLNEFBFFADI", Verified = true, UnavailableReason = "")]
public sealed class GridFightShopPriceExcel : ExcelTableBase<GridFightShopPriceConfigRow>;

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightShopPrice.json")]
// public partial class GridFightShopPriceExcel : ExcelResource
// {
//     public uint Rarity { get; set; }
//     public uint BuyGoldStar1 { get; set; }
//     public uint BuyGoldStar2 { get; set; }
//     public uint BuyGoldStar3 { get; set; }
//     public uint BuyGoldStar4 { get; set; }
//     public uint SellGoldStar1 { get; set; }
//     public uint SellGoldStar2 { get; set; }
//     public uint SellGoldStar3 { get; set; }
//     public uint SellGoldStar4 { get; set; }
//
//     [JsonIgnore] public List<uint> BuyGoldList => [BuyGoldStar1, BuyGoldStar2, BuyGoldStar3, BuyGoldStar4];
//     [JsonIgnore] public List<uint> SellGoldList => [SellGoldStar1, SellGoldStar2, SellGoldStar3, SellGoldStar4];
//
//     public override int GetId()
//     {
//         return (int)Rarity;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightShopPriceData.TryAdd(Rarity, this);
//     }
// }
