// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MazeSkill.bytes",
    "BakedConfig/ExcelOutput/MazeSkillLD.bytes",
    "BakedConfig/ExcelOutput/MazeSkillTest.bytes",
    "BakedConfig/ExcelOutput/SpecialNPCMazeSkill.bytes",
    "BakedConfig/ExcelOutput/ActivityMazeSkill.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MazeSkillExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MazeSkillExcel : ExcelTableBase<MazeSkillRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MazeSkill.json,MazeSkillLD.json", true)]
// public partial class MazeSkillExcel : ExcelResource
// {
//     public int MazeSkillId { get; set; }
//     public int MPCost { get; set; }
//     public int MazeSkilltype { get; set; }
//
//     public override int GetId()
//     {
//         return MazeSkillId;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MazeSkillData.TryAdd(MazeSkillId, this);
//     }
// }
