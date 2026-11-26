// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ContentPackageConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "ABKOCDAIGHF", Verified = true, UnavailableReason = "")]
public sealed class ContentPackageConfigExcel : ExcelTableBase<ContentPackageConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ContentPackageConfig.json")]
// public partial class ContentPackageConfigExcel : ExcelResource
// {
//     public int ContentID { get; set; }
//     public List<int> MainMissionIDList { get; set; } = [];
//     public int ActivityModuleID { get; set; }
//     public int InitEntranceID { get; set; }
//     public int AfterGuideEntranceID { get; set; }
//
//     public override int GetId()
//     {
//         return ContentID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ContentPackageConfigData.Add(ContentID, this);
//     }
//
//     public bool TouchesFloor(int floorId)
//     {
//         foreach (var entranceId in new[] { InitEntranceID, AfterGuideEntranceID })
//         {
//             if (entranceId == 0) continue;
//             if (!GameData.MapEntranceData.TryGetValue(entranceId, out var entrance)) continue;
//             if (entrance.FloorID == floorId) return true;
//         }
//
//         return false;
//     }
// }
