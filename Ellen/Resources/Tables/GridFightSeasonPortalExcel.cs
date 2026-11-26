// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightSeasonPortal.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AGLOEPHHKEP", Verified = true, UnavailableReason = "")]
public sealed class GridFightSeasonPortalExcel : ExcelTableBase<GridFightSeasonPortalConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightSeasonPortal.json")]
// public partial class GridFightSeasonPortalExcel : ExcelResource
// {
//     public uint PortalID { get; set; }
//     public uint SeasonID { get; set; }
//     public string ConditionJsonPath { get; set; } = string.Empty;
//     public uint Ratio { get; set; }
//
//     public override int GetId()
//     {
//         return (int)(SeasonID * 100000 + PortalID);
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.GridFightSeasonPortalData.TryGetValue(SeasonID, out var list))
//         {
//             list = new List<uint>();
//             GameData.GridFightSeasonPortalData[SeasonID] = list;
//         }
//         if (!list.Contains(PortalID)) list.Add(PortalID);
//     }
// }
