// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/PerformanceD.bytes",
    "BakedConfig/ExcelOutput/PerformanceDLD.bytes",
    "BakedConfig/ExcelOutput/PerformanceDS.bytes",
    "BakedConfig/ExcelOutput/PerformanceDSLD.bytes",
    "BakedConfig/ExcelOutput/PerformanceCG.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.PerformanceDExcelTable", Verified = true, UnavailableReason = "")]
public sealed class PerformanceDExcel : ExcelTableBase<PerformanceDRow>;

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("PerformanceD.json")]
// public partial class PerformanceDExcel : ExcelResource
// {
//     public int PerformanceID { get; set; }
//     public string PerformancePath { get; set; } = "";
//
//     [JsonIgnore] public LevelGraphConfigInfo? ActInfo { get; set; }
//
//     public override int GetId()
//     {
//         return PerformanceID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.PerformanceDData.Add(PerformanceID, this);
//     }
// }
