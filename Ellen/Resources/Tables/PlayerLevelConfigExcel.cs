// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/PlayerLevelConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.PlayerLevelExcelTable", Verified = true, UnavailableReason = "")]
public sealed class PlayerLevelConfigExcel : ExcelTableBase<PlayerLevelRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("PlayerLevelConfig.json")]
// public partial class PlayerLevelConfigExcel : ExcelResource
// {
//     public int Level { get; set; }
//     public int PlayerExp { get; set; }
//     public int StaminaLimit { get; set; }
//     public int LevelRewardID { get; set; }
//
//     public override int GetId()
//     {
//         return Level;
//     }
//
//     public override void Loaded()
//     {
//         GameData.PlayerLevelConfigData.Add(Level, this);
//     }
// }
