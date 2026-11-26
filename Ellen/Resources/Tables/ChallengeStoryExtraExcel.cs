// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChallengeStoryMazeExtra.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "JHOCOJEKEMD", Verified = true, UnavailableReason = "")]
public sealed class ChallengeStoryExtraExcel : ExcelTableBase<ChallengeStoryMazeExtraConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChallengeStoryMazeExtra.json")]
// public partial class ChallengeStoryExtraExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public uint TurnLimit { get; set; }
//     public int ClearScore { get; set; }
//     public List<int>? BattleTargetID { get; set; }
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
//             challengeExcel.SetStoryExcel(this);
//         }
//     }
// }
