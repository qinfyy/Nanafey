// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ExpeditionReward.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ExpeditionRewardExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ExpeditionRewardExcel : ExcelTableBase<ExpeditionRewardRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ExpeditionReward.json")]
// public partial class ExpeditionRewardExcel : ExcelResource
// {
//     public int ExpeditionID { get; set; }
//     public int Duration { get; set; }
//     public int AvatarNum { get; set; }
//     public int RewardID { get; set; }
//     public int ExtraRewardID { get; set; }
//
//     public override int GetId()
//     {
//         return ExpeditionID * 100 + Duration;
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.ExpeditionRewardData.TryGetValue(ExpeditionID, out var list))
//         {
//             list = [];
//             GameData.ExpeditionRewardData[ExpeditionID] = list;
//         }
//
//         list.Add(this);
//     }
// }
