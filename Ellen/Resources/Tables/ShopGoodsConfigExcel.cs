// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ShopGoodsConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ShopGoodsConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ShopGoodsConfigExcel : ExcelTableBase<ShopGoodsConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Proto;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ShopGoodsConfig.json")]
// public partial class ShopGoodsConfigExcel : ExcelResource
// {
//     public int GoodsID { get; set; }
//     public int ShopID { get; set; }
//     public int ItemID { get; set; }
//     public int ItemCount { get; set; }
//     public List<int> CurrencyList { get; set; } = [];
//     public List<int> CurrencyCostList { get; set; } = [];
//
//     [JsonIgnore] public Dictionary<int, int> CostList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return GoodsID;
//     }
//
//     public override void Loaded()
//     {
//         for (var i = 0; i < CurrencyList.Count; i++) CostList.Add(CurrencyList[i], CurrencyCostList[i]);
//     }
//
//     public override void AfterAllDone()
//     {
//         var shopConfig = GameData.ShopConfigData[ShopID];
//         shopConfig.Goods.Add(this);
//     }
//
//     public Goods ToProto()
//     {
//         return new Goods
//         {
//             EndTime = uint.MaxValue,
//             GoodsId = (uint)GoodsID,
//             ItemId = (uint)ItemID
//         };
//     }
// }
