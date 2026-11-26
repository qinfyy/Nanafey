// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RollShopReward.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "LBFPAFJKCGN", Verified = true, UnavailableReason = "")]
public sealed class RollShopRewardExcel : ExcelTableBase<RollShopRewardRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RollShopReward.json")]
// public partial class RollShopRewardExcel : ExcelResource
// {
//     public uint GroupID { get; set; }
//     public uint RewardID { get; set; }
//
//     public override int GetId()
//     {
//         return (int)RewardID;
//     }
//
//
//     public override void Loaded()
//     {
//         GameData.RollShopRewardData.Add(GetId(), this);
//     }
// }
