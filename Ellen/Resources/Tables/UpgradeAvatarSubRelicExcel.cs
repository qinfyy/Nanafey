// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/UpgradeAvatarSubRelic.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "CNHFFFHMADB", Verified = true, UnavailableReason = "")]
public sealed class UpgradeAvatarSubRelicExcel : ExcelTableBase<CCDMGPLMKHJ>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Ellen.Enums.Item;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("UpgradeAvatarSubRelic.json")]
// public partial class UpgradeAvatarSubRelicExcel : ExcelResource
// {
//     [JsonProperty("GOBEGPKDLLF")]
//     public uint RelicLevel { get; set; }
//
//     [JsonProperty("COACLFEBBDA")]
//     [JsonConverter(typeof(StringEnumConverter))]
//     public UpgradeAvatarSubRelicTypeEnum SubType { get; set; }
//
//     [JsonProperty("JLLLGAGBEMF")]
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RarityEnum Rarity { get; set; }
//
//
//     [JsonProperty("GEEKCAGBGMN")]
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RelicTypeEnum Type { get; set; }
//
//     [JsonProperty("PINMGEKOAKM")]
//     public List<UpgradeAvatarSubAffixInfo> SubAffixes { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)SubType;
//     }
//
//     public override void Loaded()
//     {
//         GameData.UpgradeAvatarSubRelicData.TryAdd(SubType, []);
//         GameData.UpgradeAvatarSubRelicData[SubType].TryAdd(Rarity, []);
//         GameData.UpgradeAvatarSubRelicData[SubType][Rarity].TryAdd(RelicLevel, []);
//         GameData.UpgradeAvatarSubRelicData[SubType][Rarity][RelicLevel].TryAdd(Type, this);
//     }
// }
//
// public partial class UpgradeAvatarSubAffixInfo
// {
//     [JsonProperty("KHADHNNCFLH")]
//     public uint AffixCount { get; set; }
//
//     [JsonProperty("LKOEFDPJGKD")]
//     [JsonConverter(typeof(StringEnumConverter))]
//     public AvatarPropertyTypeEnum AffixProperty { get; set; }
// }
