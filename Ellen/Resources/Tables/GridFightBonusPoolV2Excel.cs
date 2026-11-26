// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightBonusPoolV2.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "PBMMFHHDLHF", Verified = true, UnavailableReason = "")]
public sealed class GridFightBonusPoolV2Excel : ExcelTableBase<GridFightRandomBonusPoolConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightBonusPoolV2.json")]
// public partial class GridFightBonusPoolV2Excel : ExcelResource
// {
//     public uint RandomBonusID { get; set; }
//     public uint TotalValue { get; set; }
//     public List<uint> BonusList { get; set; } = [];
//     public List<uint> BonusMaxNumberList { get; set; } = [];
//     public List<uint> BonusWeightList { get; set; } = [];
//
//     public override int GetId() => (int)RandomBonusID;
//
//     public override void Loaded()
//     {
//         GameData.GridFightBonusPoolV2Data[RandomBonusID] = this;
//     }
// }
