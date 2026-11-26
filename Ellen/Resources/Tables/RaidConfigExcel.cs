// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RaidConfig.bytes",
    "BakedConfig/ExcelOutput/RaidConfigLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.RaidConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RaidConfigExcel : ExcelTableBase<RaidConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Scene;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RaidConfig.json")]
// public partial class RaidConfigExcel : ExcelResource
// {
//     public int RaidID { get; set; }
//     public int HardLevel { get; set; }
//
//     public int FinishEntranceID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RaidTeamTypeEnum TeamType { get; set; }
//
//     public List<int> TrialAvatarList { get; set; } = [];
//     public List<int> MainMissionIDList { get; set; } = [];
//
//     public bool LockCaptain { get; set; }
//     public int LockCaptainAvatarID { get; set; }
//
//     public override int GetId()
//     {
//         return RaidID * 100 + HardLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RaidConfigData.Add(GetId(), this);
//     }
// }
