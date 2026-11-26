// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightCombinationBonus.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "EGJJKIDCNMG", Verified = true, UnavailableReason = "")]
public sealed class GridFightCombinationBonusExcel : ExcelTableBase<GridFightCombinationBonusConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightCombinationBonus.json")]
// public partial class GridFightCombinationBonusExcel : ExcelResource
// {
//     public uint BonusID { get; set; }
//     public List<uint> CombinationBonusList { get; set; } = [];
//     public List<uint> BonusNumberList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)BonusID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightCombinationBonusData.TryAdd(BonusID, this);
//     }
// }
