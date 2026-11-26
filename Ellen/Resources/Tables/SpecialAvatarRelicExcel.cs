// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/SpecialAvatarRelic.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "KOLAAAHNPGB", Verified = true, UnavailableReason = "")]
public sealed class SpecialAvatarRelicExcel : ExcelTableBase<SpecialAvatarRelicRow>;

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("SpecialAvatarRelic.json")]
// public partial class SpecialAvatarRelicExcel : ExcelResource
// {
//     public int RelicPropertyType { get; set; }
//     public List<SpecialAvatarRelicInfo> RelicIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return RelicPropertyType;
//     }
//
//     public override void Loaded()
//     {
//         GameData.SpecialAvatarRelicData[GetId()] = this;
//     }
// }
//
// public partial class SpecialAvatarRelicInfo
// {
//     [JsonProperty("BDHIKPAMCJF")] public int RelicID { get; set; }
//
//     [JsonProperty("PKAFFFBFJII")] public int RelicLevel { get; set; }
// }
