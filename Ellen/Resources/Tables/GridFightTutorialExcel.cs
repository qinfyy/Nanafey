// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightTutorialStage.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "FPDCFBAMLKC", Verified = true, UnavailableReason = "")]
public sealed class GridFightTutorialExcel : ExcelTableBase<GridFightTutorialStageConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightTutorialStage.json")]
// public partial class GridFightTutorialStageExcel : ExcelResource
// {
//     public uint DivisionID { get; set; }
//
//     public override int GetId() => (int)DivisionID;
//
//     public override void Loaded()
//     {
//         GameData.GridFightTutorialStageData[DivisionID] = this;
//     }
// }
//
// [ResourceEntity("GridFightTutorialStageNode.json")]
// public partial class GridFightTutorialStageNodeExcel : ExcelResource
// {
//     public uint DivisionID { get; set; }
//     public uint ChapterID { get; set; }
//     public uint SectionID { get; set; }
//     public uint Unlock { get; set; }
//
//     public override int GetId() => HashCode.Combine(DivisionID, ChapterID, SectionID, Unlock);
//
//     public override void Loaded()
//     {
//         GameData.GridFightTutorialStageNodeData.Add(this);
//     }
// }
