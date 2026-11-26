// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/FinishWay.bytes",
    "BakedConfig/ExcelOutput/FinishWayRogue.bytes",
    "BakedConfig/ExcelOutput/RogueDLCFinishWay.bytes",
    "BakedConfig/ExcelOutput/RogueTournFinishway.bytes",
    "BakedConfig/ExcelOutput/RogueMagicFinishway.bytes",
    "BakedConfig/ExcelOutput/PlanetFesFinishway.bytes",
    "BakedConfig/ExcelOutput/ActivityHipplenFinishWay.bytes",
    "BakedConfig/ExcelOutput/LimaoNewsFinishway.bytes",
    "BakedConfig/ExcelOutput/IdleLiveFinishway.bytes",
    "BakedConfig/ExcelOutput/GridFightPrayQuestFinishWay.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.FinishWayExcelTable", Verified = true, UnavailableReason = "")]
public sealed class FinishWayExcel : ExcelTableBase<FinishWayRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Mission;
// using Ellen.Enums.Quest;
// using Ellen.Util;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("FinishWay.json,FinishWayRogue.json,RogueDLCFinishWay.json", true)]
// public partial class FinishWayExcel : ExcelResource
// {
//     public List<int> ParamIntList { get; set; } = [];
//     public string ParamStr1 { get; set; } = "";
//     public List<MappingInfoItem> ParamItemList { get; set; } = [];
//     public int MazeFloorID { get; set; }
//     public int Progress { get; set; }
//     public int ID { get; set; }
//
//     [JsonConverter(typeof(SafeStringEnumConverter<QuestParaTypeEnum>))]
//     public QuestParaTypeEnum ParamType { get; set; }
//
//     public int ParamInt1 { get; set; }
//     public int ParamInt2 { get; set; }
//     public int MazeDimensionID { get; set; }
//     public int MazePlaneID { get; set; }
//
//     [JsonConverter(typeof(SafeStringEnumConverter<MissionFinishTypeEnum>))]
//     public MissionFinishTypeEnum FinishType { get; set; }
//
//     public int ParamInt3 { get; set; }
//     public bool IsBackTrack { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.FinishWayData.TryAdd(ID, this);
//     }
// }
