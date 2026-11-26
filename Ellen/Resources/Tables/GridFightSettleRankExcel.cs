// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightSettleRank.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "PNNJAANGNLF", Verified = true, UnavailableReason = "")]
public sealed class GridFightSettleRankExcel : ExcelTableBase<GridFightSettleRankRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightSettleRank.json")]
// public partial class GridFightSettleRankExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint Rank_LeftInterval { get; set; }
//     public uint Rank_RightInterval { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightSettleRankData.TryAdd(ID, this);
//     }
// }
