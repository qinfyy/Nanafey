// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightSeasonModule.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "ANEONDIFKOM", Verified = true, UnavailableReason = "")]
public sealed class GridFightSeasonModuleExcel : ExcelTableBase<GridFightSeasonModuleConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightSeasonModule.json")]
// public partial class GridFightSeasonModuleExcel : ExcelResource
// {
//     public uint SeasonID { get; set; }
//     public uint SubSeasonID { get; set; }
//     public uint ActivityModuleID { get; set; }
//     public uint MaxRewardExp { get; set; }
//
//     public override int GetId() => (int)(SeasonID * 100 + SubSeasonID);
//
//     public override void Loaded()
//     {
//         GameData.GridFightSeasonModuleData[GetId()] = this;
//     }
// }
