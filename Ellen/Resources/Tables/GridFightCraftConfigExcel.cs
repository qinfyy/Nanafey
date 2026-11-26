// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightCraftConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "JBHLKHOJNBG", Verified = true, UnavailableReason = "")]
public sealed class GridFightCraftConfigExcel : ExcelTableBase<GridFightCraftConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightCraftConfig.json")]
// public partial class GridFightCraftConfigExcel : ExcelResource
// {
//     public uint CraftID { get; set; }
//     public uint CraftEquipID { get; set; }
//     public List<uint> CostEquipList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)CraftID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightCraftConfigData.TryAdd(CraftID, this);
//     }
// }
