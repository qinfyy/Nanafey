// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/StageInvasionBuff.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.StageInvasionBuffExcelTable", Verified = true, UnavailableReason = "")]
public sealed class StageInvasionBuffExcel : ExcelTableBase<StageInvasionBuffRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("StageInvasionBuff.json")]
// public partial class StageInvasionBuffExcel : ExcelResource
// {
//     public int InvasionID { get; set; }
//     public int MazeBuffID { get; set; }
//
//     public override int GetId()
//     {
//         return InvasionID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.StageInvasionBuffData.TryAdd(GetId(), this);
//     }
// }
