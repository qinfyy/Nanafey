// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/BattleEventData.bytes",
    "BakedConfig/ExcelOutputGameCore/BattleEventDataLD.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightBackBEData.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "DNLOCNCJNIG", Verified = true, UnavailableReason = "")]
public sealed class BattleEventDataExcel : ExcelTableBase<BattleEventDataRow>;

// 以下为暂停使用的旧表。
// using System.Text.RegularExpressions;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("BattleEventData.json")]
// public partial class BattleEventDataExcel : ExcelResource
// {
//     public int BattleEventID { get; set; }
//     public string Config { get; set; } = "";
//
//     [GeneratedRegex(@"(?<=Avatar_RogueBattleevent)(.*?)(?=_Config.json)")]
//     private static partial Regex RegexConfig();
//
//     public override int GetId()
//     {
//         return BattleEventID;
//     }
//
//     public override void Loaded()
//     {
//         var match = RegexConfig().Match(Config);
//         if (match.Success && int.TryParse(match.Value, out var rogueBuffType))
//             GameData.RogueBattleEventData.TryAdd(rogueBuffType, this);
//     }
// }
