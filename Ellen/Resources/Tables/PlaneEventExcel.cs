// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/PlaneEvent.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.PlaneEventExcelTable", Verified = true, UnavailableReason = "")]
public sealed class PlaneEventExcel : ExcelTableBase<PlaneEventRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("PlaneEvent.json")]
// public partial class PlaneEventExcel : ExcelResource
// {
//     public int EventID { get; set; }
//     public int WorldLevel { get; set; }
//     public int Reward { get; set; }
//     public List<int> DropList { get; set; } = [];
//     public int StageID { get; set; }
//
//     public override int GetId()
//     {
//         return EventID * 10 + WorldLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.PlaneEventData.Add(GetId(), this);
//     }
// }
