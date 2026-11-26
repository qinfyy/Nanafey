// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengeBossMazeExtra.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "OMNNHBDHJLK", Verified = true, UnavailableReason = "")]
public sealed class ChallengeBossExtraExcel : ExcelTableBase<ChallengeBossMazeExtraConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengeBossMazeExtra.json")]
// public partial class ChallengeBossExtraExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int MonsterID1 { get; set; }
//     public int MonsterID2 { get; set; }
//
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void AfterAllDone()
//     {
//         if (GameData.ChallengeConfigData.ContainsKey(ID))
//         {
//             var challengeExcel = GameData.ChallengeConfigData[ID];
//             challengeExcel.SetBossExcel(this);
//         }
//     }
// }
