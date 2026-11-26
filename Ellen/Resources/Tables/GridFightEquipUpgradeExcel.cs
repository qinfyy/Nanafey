// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightEquipUpgrade.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.GridFightEquipUpgradeConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class GridFightEquipUpgradeExcel : ExcelTableBase<GridFightEquipUpgradeConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightEquipUpgrade.json")]
// public partial class GridFightEquipUpgradeExcel : ExcelResource
// {
//     public uint PreID { get; set; }
//     public uint UpgradeID { get; set; }
//
//     public override int GetId()
//     {
//         return (int)PreID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightEquipUpgradeData.TryAdd(PreID, this);
//     }
// }
