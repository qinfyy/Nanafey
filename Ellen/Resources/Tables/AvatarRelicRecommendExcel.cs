// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/AvatarRelicRecommend.bytes",
    "BakedConfig/ExcelOutput/AvatarRelicRecommendLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.AvatarRelicRecommendExcelTable", Verified = true, UnavailableReason = "")]
public sealed class AvatarRelicRecommendExcel : ExcelTableBase<AvatarRelicRecommendRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AvatarRelicRecommend.json")]
// public partial class AvatarRelicRecommendExcel : ExcelResource
// {
//     public uint AvatarID { get; set; }
//     public List<uint> Set4IDList { get; set; } = [];
//     public List<uint> Set2IDList { get; set; } = [];
//     public List<uint> ScoreRankList { get; set; } = [];
//     public List<AvatarRelicRecommendMainAffix> PropertyList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)AvatarID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.AvatarRelicRecommendData.TryAdd(AvatarID, this);
//     }
// }
//
// public partial class AvatarRelicRecommendMainAffix
// {
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RelicTypeEnum RelicType { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public AvatarPropertyTypeEnum PropertyType { get; set; }
// }
