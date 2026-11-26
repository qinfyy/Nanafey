// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ActionPointOverdraw.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ActionPointOverdrawExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ActionPointOverdrawExcel : ExcelTableBase<ActionPointOverdrawRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ActionPointOverdraw.json")]
// public partial class ActionPointOverdrawExcel : ExcelResource
// {
//     public int ActionPoint { get; set; }
//     public int MazeBuff { get; set; }
//
//     public override int GetId()
//     {
//         return ActionPoint;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ActionPointOverdrawData.Add(ActionPoint, this);
//     }
// }
