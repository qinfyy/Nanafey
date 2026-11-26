// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/RelicSubAffixConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.RelicSubAffixConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RelicSubAffixConfigExcel : ExcelTableBase<RelicSubAffixConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RelicSubAffixConfig.json")]
// public partial class RelicSubAffixConfigExcel : ExcelResource
// {
//     public int GroupID { get; set; }
//     public int AffixID { get; set; }
//
//     public int StepNum { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public AvatarPropertyTypeEnum Property { get; set; }
//
//
//     public override int GetId()
//     {
//         return GroupID * 100 + AffixID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RelicSubAffixData.TryGetValue(GroupID, out var affixes);
//         if (affixes != null)
//             affixes[AffixID] = this;
//         else
//             GameData.RelicSubAffixData[GroupID] = new Dictionary<int, RelicSubAffixConfigExcel> { { AffixID, this } };
//     }
// }
