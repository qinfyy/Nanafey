// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/AvatarGlobalBuffConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.AvatarGlobalBuffConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class AvatarGlobalBuffConfigExcel : ExcelTableBase<AvatarGlobalBuffConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AvatarGlobalBuffConfig.json")]
// public partial class AvatarGlobalBuffConfigExcel : ExcelResource
// {
//     public int AvatarID { get; set; }
//     public int MazeBuffID { get; set; }
//
//     public override int GetId()
//     {
//         return MazeBuffID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.AvatarGlobalBuffConfigData.TryAdd(MazeBuffID, this);
//     }
// }
