// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ItemUseData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ItemUseDataExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ItemUseDataExcel : ExcelTableBase<ItemUseDataRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ItemUseData.json")]
// public partial class ItemUseDataExcel : ExcelResource
// {
//     public int UseDataID { get; set; }
//     public int UseMultipleMax { get; set; }
//     public List<int> UseParam { get; set; } = [];
//     public bool IsAutoUse { get; set; }
//
//     public override int GetId()
//     {
//         return UseDataID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ItemUseDataData.TryAdd(UseDataID, this);
//     }
// }
