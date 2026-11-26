// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/RelicMainAffixConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.RelicMainAffixConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RelicMainAffixConfigExcel : ExcelTableBase<RelicMainAffixConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RelicMainAffixConfig.json")]
// public partial class RelicMainAffixConfigExcel : ExcelResource
// {
//     public int GroupID { get; set; }
//     public int AffixID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public AvatarPropertyTypeEnum Property { get; set; }
//
//     public override int GetId()
//     {
//         return GroupID * 100 + AffixID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RelicMainAffixData.TryGetValue(GroupID, out var affixes);
//         if (affixes != null)
//             affixes[AffixID] = this;
//         else
//             GameData.RelicMainAffixData[GroupID] = new Dictionary<int, RelicMainAffixConfigExcel> { { AffixID, this } };
//     }
// }
