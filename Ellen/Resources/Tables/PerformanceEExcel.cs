// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/PerformanceE.bytes",
    "BakedConfig/ExcelOutput/PerformanceELD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.PerformanceEExcelTable", Verified = true, UnavailableReason = "")]
public sealed class PerformanceEExcel : ExcelTableBase<PerformanceERow>;

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("PerformanceE.json")]
// public partial class PerformanceEExcel : ExcelResource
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
//         GameData.PerformanceEData.Add(PerformanceID, this);
//     }
// }
