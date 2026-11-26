// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RewardData.bytes",
    "BakedConfig/ExcelOutput/RewardDataLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.RewardExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RewardDataExcel : ExcelTableBase<RewardRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RewardData.json")]
// public partial class RewardDataExcel : ExcelResource
// {
//     public int RewardID { get; set; }
//     public int Hcoin { get; set; }
//     public int ItemID_1 { get; set; }
//     public int Count_1 { get; set; }
//     public int ItemID_2 { get; set; }
//     public int Count_2 { get; set; }
//     public int ItemID_3 { get; set; }
//     public int Count_3 { get; set; }
//     public int ItemID_4 { get; set; }
//     public int Count_4 { get; set; }
//     public int ItemID_5 { get; set; }
//     public int Count_5 { get; set; }
//     public int ItemID_6 { get; set; }
//     public int Count_6 { get; set; }
//
//     public override int GetId()
//     {
//         return RewardID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RewardDataData[RewardID] = this;
//     }
//
//     public List<(int, int)> GetItems()
//     {
//         var items = new List<(int, int)>();
//         if (ItemID_1 != 0) items.Add((ItemID_1, Count_1));
//         if (ItemID_2 != 0) items.Add((ItemID_2, Count_2));
//         if (ItemID_3 != 0) items.Add((ItemID_3, Count_3));
//         if (ItemID_4 != 0) items.Add((ItemID_4, Count_4));
//         if (ItemID_5 != 0) items.Add((ItemID_5, Count_5));
//         if (ItemID_6 != 0) items.Add((ItemID_6, Count_6));
//         return items;
//     }
// }
