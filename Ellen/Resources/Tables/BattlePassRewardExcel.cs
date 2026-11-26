// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/BattlePassReward.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.BattlePassRewardDisplayExcelTable", Verified = true, UnavailableReason = "")]
public sealed class BattlePassRewardExcel : ExcelTableBase<BattlePassRewardDisplayRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("BattlePassReward.json")]
// public partial class BattlePassRewardExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int RewardItem { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         if (RewardItem > 0)
//             GameData.BattlePassRewardItemIds.Add(RewardItem);
//     }
// }
