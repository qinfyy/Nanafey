// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightDivisionStage.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.GridFightDivisionStageExcelTable", Verified = true, UnavailableReason = "")]
public sealed class GridFightDivisionStageExcel : ExcelTableBase<GridFightDivisionStageRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightDivisionStage.json")]
// public partial class GridFightDivisionStageExcel : ExcelResource
// {
//     public uint DivisionID { get; set; }
//     public uint EnemyDifficultyLevel { get; set; }
//     public List<uint> AffixChooseNumList { get; set; } = [];
//     public uint ExpModify { get; set; }
//     public uint SeasonID { get; set; }
//     // 配表：进入遭遇关卡时按 (BinaryNodeDiffAddRule, 遭遇 quality) 查 GridFightBinaryDiffAddRule
//     public uint BinaryNodeDiffAddRule { get; set; }
//
//     public override int GetId()
//     {
//         return (int)DivisionID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightDivisionStageData.TryAdd(DivisionID, this);
//     }
// }
