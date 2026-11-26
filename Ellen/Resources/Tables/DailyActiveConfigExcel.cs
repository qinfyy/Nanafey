// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/DailyActiveConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.DailyActiveConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class DailyActiveConfigExcel : ExcelTableBase<DailyActiveConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("DailyActiveConfig.json")]
// public partial class DailyActiveConfigExcel : ExcelResource
// {
//     public int WorldLevel { get; set; }
//     public int Level { get; set; }
//     public int DailyActivePoint { get; set; }
//     public int DailyActiveReward { get; set; }
//
//     public override int GetId()
//     {
//         return WorldLevel * 100 + Level;
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.DailyActiveConfigData.TryGetValue(WorldLevel, out var list))
//         {
//             list = [];
//             GameData.DailyActiveConfigData[WorldLevel] = list;
//         }
//
//         list.Add(this);
//     }
// }
