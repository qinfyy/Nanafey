// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/StoryLineFloorData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "NGDAAOKNGNJ", Verified = true, UnavailableReason = "")]
public sealed class StoryLineFloorDataExcel : ExcelTableBase<StoryLineFloorDataRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("StoryLineFloorData.json")]
// public partial class StoryLineFloorDataExcel : ExcelResource
// {
//     public int FloorID { get; set; }
//     public int StoryLineID { get; set; }
//     public int DimensionID { get; set; }
//
//     public override int GetId()
//     {
//         return FloorID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.StoryLineFloorDataData.TryGetValue(StoryLineID, out var data);
//         if (data == null)
//         {
//             data = [];
//             GameData.StoryLineFloorDataData.Add(StoryLineID, data);
//         }
//
//         data.Add(FloorID, this);
//     }
// }
