// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/StageInvasionConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AMEINMHLDNA", Verified = true, UnavailableReason = "")]
public sealed class StageInvasionConfigExcel : ExcelTableBase<StageInvasionConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("StageInvasionConfig.json")]
// public partial class StageInvasionConfigExcel : ExcelResource
// {
//     public int StageID { get; set; }
//     public int InvasionID { get; set; }
//
//     public override int GetId()
//     {
//         return StageID;
//     }
//
//     public override void AfterAllDone()
//     {
//         if (!GameData.StageConfigData.TryGetValue(StageID, out var stage)) return;
//         if (!GameData.StageInvasionBuffData.TryGetValue(InvasionID, out var buff)) return;
//         stage.InvasionMazeBuffID = buff.MazeBuffID;
//     }
// }
