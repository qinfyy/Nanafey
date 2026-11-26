// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MonsterDrop.bytes",
    "BakedConfig/ExcelOutput/MonsterDropTest.bytes",
    "BakedConfig/ExcelOutput/MonsterDropUnique.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MonsterDropExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MonsterDropExcel : ExcelTableBase<MonsterDropRow>;

// 以下为暂停使用的旧表。
// using Ellen.Resourcesbase.Inventory;
// using Ellen.Util;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MonsterDrop.json")]
// public partial class MonsterDropExcel : ExcelResource
// {
//     public int MonsterTemplateID { get; set; }
//     public int WorldLevel { get; set; }
//     public int AvatarExpReward { get; set; }
//
//     public List<MonsterDropItem> DisplayItemList { get; set; } = [];
//
//     [JsonIgnore] public List<MonsterDropItem> DropItemList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return MonsterTemplateID * 10 + WorldLevel;
//     }
//
//     public override void AfterAllDone()
//     {
//         foreach (var item in DisplayItemList)
//         {
//             GameData.ItemConfigData.TryGetValue(item.ItemID, out var config);
//             if (config == null) continue;
//             //double mod = config.Rarity switch
//             //{
//             //    Enums.ItemRarityEnum.NotNormal => 0.8,
//             //    Enums.ItemRarityEnum.Rare => 0.3,
//             //    Enums.ItemRarityEnum.VeryRare => 0.125,
//             //    Enums.ItemRarityEnum.SuperRare => 0,
//             //    _ => 1,
//             //};
//             double mod = 1; // TODO: Implement rarity
//             double count = WorldLevel + 3;
//             var maxCount = (int)(count * mod);
//             var minCount = (int)(count * mod * 0.5);
//             item.MinCount = minCount;
//             item.MaxCount = maxCount;
//             DropItemList.Add(item);
//         }
//
//         GameData.MonsterDropData.Add(GetId(), this);
//     }
//
//     public List<ItemData> CalculateDrop()
//     {
//         var result = new List<ItemData>();
//         foreach (var item in DropItemList)
//         {
//             var count = Random.Shared.Next(item.MinCount, item.MaxCount + 1);
//             result.Add(new ItemData
//             {
//                 ItemId = item.ItemID,
//                 Count = count * ConfigManager.Config.ServerOption.ValidFarmingDropRate()
//             });
//         }
//
//         return result;
//     }
// }
//
// public partial class MonsterDropItem
// {
//     public int ItemID { get; set; }
//
//     [JsonIgnore] public int MinCount { get; set; }
//
//     [JsonIgnore] public int MaxCount { get; set; }
// }
