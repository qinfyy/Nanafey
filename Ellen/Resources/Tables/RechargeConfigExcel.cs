// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RechargeConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "HCNPACNGMJK", Verified = true, UnavailableReason = "")]
public sealed class RechargeConfigExcel : ExcelTableBase<RechargeConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RechargeConfig.json")]
// public partial class RechargeConfigExcel : ExcelResource
// {
//     public string TierID { get; set; } = "";
//     public string ProductID { get; set; } = "";
//     public int GiftType { get; set; }
//     public int ListOrder { get; set; }
//     public int FirstCharge { get; set; }
//     public int NormalCharge { get; set; }
//
//     public override int GetId()
//     {
//         return TierID.GetHashCode();
//     }
//
//     public override void Loaded()
//     {
//         GameData.RechargeConfigData[ProductID] = this;
//     }
// }
