// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/SubMission.bytes",
    "BakedConfig/ExcelOutput/SubMissionLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.SubMissionExcelTable", Verified = true, UnavailableReason = "")]
public sealed class SubMissionExcel : ExcelTableBase<SubMissionRow>;

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("SubMission.json")]
// public partial class SubMissionExcel : ExcelResource
// {
//     public int SubMissionID { get; set; }
//
//     public HashName TargetText { get; set; } = new();
//
//     [JsonIgnore] public int MainMissionID { get; set; }
//
//     [JsonIgnore] public MissionInfo? MainMissionInfo { get; set; }
//
//     [JsonIgnore] public SubMissionInfo? SubMissionInfo { get; set; }
//
//     [JsonIgnore] public LevelGraphConfigInfo? SubMissionTaskInfo { get; set; }
//
//     public override int GetId()
//     {
//         return SubMissionID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.SubMissionData[GetId()] = this;
//     }
// }
//
// public partial class SubMissionData(int missionId)
// {
//     public int MissionId { get; set; } = missionId;
//     public int MainMissionId { get; set; }
//
//     public MissionInfo? MainMissionInfo { get; set; }
//
//     public SubMissionInfo? SubMissionInfo { get; set; }
//
//     public LevelGraphConfigInfo? SubMissionTaskInfo { get; set; }
// }
