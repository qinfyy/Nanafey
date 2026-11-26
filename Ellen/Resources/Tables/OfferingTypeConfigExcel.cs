// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/OfferingTypeConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "ONNGDPFDIKP", Verified = true, UnavailableReason = "")]
public sealed class OfferingTypeConfigExcel : ExcelTableBase<OfferingTypeConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("OfferingTypeConfig.json")]
// public partial class OfferingTypeConfigExcel : ExcelResource
// {
//     public int MaxLevel { get; set; }
//     public int ItemID { get; set; }
//     public int ActivityModuleID { get; set; }
//     public int LongTailLimit { get; set; }
//     public int ID { get; set; }
//     public int UnlockID { get; set; }
//     public bool IsAutoOffer { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.OfferingTypeConfigData.TryAdd(ID, this);
//     }
// }
