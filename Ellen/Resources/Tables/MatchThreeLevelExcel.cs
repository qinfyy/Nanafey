// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MatchThreeLevel.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MatchThreeLevelExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MatchThreeLevelExcel : ExcelTableBase<MatchThreeLevelRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MatchThreeLevel.json")]
// public partial class MatchThreeLevelExcel : ExcelResource
// {
//     public int Mode { get; set; }
//     public int OpponentBirdID { get; set; }
//     public int GoMissionCondition { get; set; }
//     public int LevelID { get; set; }
//     public int PlayerID { get; set; }
//     public int LevelMission { get; set; }
//     public int UnlockID { get; set; }
//     public int TurnStep { get; set; }
//     public int OpponentID { get; set; }
//     public int PlayerBirdID { get; set; }
//     public int RewardID { get; set; }
//
//     public override int GetId()
//     {
//         return LevelID * 10 + Mode;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MatchThreeLevelData.TryAdd(LevelID * 10 + Mode, this);
//     }
// }
