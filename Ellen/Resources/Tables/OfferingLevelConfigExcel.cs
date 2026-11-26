// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/OfferingLevelConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "FBLLCDHIPIO", Verified = true, UnavailableReason = "")]
public sealed class OfferingLevelConfigExcel : ExcelTableBase<OfferingLevelConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("OfferingLevelConfig.json")]
// public partial class OfferingLevelConfigExcel : ExcelResource
// {
//     public int ItemCost { get; set; }
//     public int Level { get; set; }
//     public int RewardID { get; set; }
//     public int TypeID { get; set; }
//     public int UnlockID { get; set; }
//
//     public override int GetId()
//     {
//         return TypeID * 1000 + Level;
//     }
//
//     public override void Loaded()
//     {
//         GameData.OfferingLevelConfigData.TryAdd(TypeID, []);
//         GameData.OfferingLevelConfigData[TypeID].Add(Level, this);
//     }
// }
