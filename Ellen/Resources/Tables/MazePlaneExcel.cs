// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MazePlane.bytes",
    "BakedConfig/ExcelOutput/MazePlaneLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MazePlaneExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MazePlaneExcel : ExcelTableBase<MazePlaneRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Scene;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MazePlane.json", true)]
// public partial class MazePlaneExcel : ExcelResource
// {
//     public int PlaneID { get; set; }
//     public int WorldID { get; set; }
//     public int StartFloorID { get; set; }
//     public HashName PlaneName { get; set; } = new();
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public PlaneTypeEnum PlaneType { get; set; }
//
//     public override int GetId()
//     {
//         return PlaneID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MazePlaneData.Add(PlaneID, this);
//     }
// }
