// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MapEntrance.bytes",
    "BakedConfig/ExcelOutput/MapEntranceLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MapEntryExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MapEntranceExcel : ExcelTableBase<MapEntryRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MapEntrance.json", true)]
// public partial class MapEntranceExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int PlaneID { get; set; }
//     public int FloorID { get; set; }
//     public int StartGroupID { get; set; }
//     public int StartAnchorID { get; set; }
//
//     public List<int> FinishMainMissionList { get; set; } = [];
//     public List<int> FinishSubMissionList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MapEntranceData.Add(ID, this);
//     }
// }
