// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightSeasonAugment.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "EINDOIIAMOB", Verified = true, UnavailableReason = "")]
public sealed class GridFightSeasonAugmentExcel : ExcelTableBase<GridFightSeasonAugmentConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightSeasonAugment.json")]
// public partial class GridFightSeasonAugmentExcel : ExcelResource
// {
//     public uint AugmentID { get; set; }
//     public uint SeasonID { get; set; }
//
//     public override int GetId() => (int)(SeasonID * 1000000 + AugmentID);
//
//     public override void Loaded()
//     {
//         if (!GameData.GridFightSeasonAugmentData.TryGetValue(SeasonID, out var list))
//             GameData.GridFightSeasonAugmentData[SeasonID] = list = [];
//         list.Add(AugmentID);
//     }
// }
