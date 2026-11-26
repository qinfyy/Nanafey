// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ItemUseBuffData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ItemUseBuffDataExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ItemUseBuffDataExcel : ExcelTableBase<ItemUseBuffDataRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ItemUseBuffData.json")]
// public partial class ItemUseBuffDataExcel : ExcelResource
// {
//     public int UseDataID { get; set; }
//     public float PreviewSkillPoint { get; set; }
//     public float PreviewHPRecoveryPercent { get; set; }
//     public float PreviewHPRecoveryValue { get; set; }
//     public int MazeBuffID { get; set; }
//     public int MazeBuffID2 { get; set; }
//     public float PreviewPowerPercent { get; set; }
//
//     public override int GetId()
//     {
//         return UseDataID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ItemUseBuffDataData.TryAdd(UseDataID, this);
//     }
// }
