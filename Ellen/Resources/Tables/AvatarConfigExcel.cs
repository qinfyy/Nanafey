// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/AvatarConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarConfigLD.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarTestConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarConfigTrial.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityAvatarConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityAvatarConfigLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.AvatarExcelTable", Verified = true, UnavailableReason = "")]
public sealed class AvatarConfigExcel : ExcelTableBase<AvatarRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Ellen.Enums.Item;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AvatarConfig.json,AvatarConfigTrial.json,AvatarConfigLD.json", true)]
// public partial class AvatarConfigExcel : ExcelResource
// {
//     [JsonIgnore] public Dictionary<int, List<AvatarSkillTreeConfigExcel>> DefaultSkillTree { get; set; } = [];
//     [JsonIgnore] public string? Name { get; set; }
//     [JsonIgnore] public Dictionary<int, List<AvatarSkillTreeConfigExcel>> SkillTree { get; set; } = [];
//
//     public int AvatarID { get; set; } = 0;
//     public int AdventurePlayerID { get; set; }
//     public HashName AvatarName { get; set; } = new();
//     public int ExpGroup { get; set; } = 0;
//     public int MaxPromotion { get; set; } = 0;
//     public int MaxRank { get; set; } = 0;
//     public List<int> RankIDList { get; set; } = [];
//     public string? JsonPath { get; set; } = "";
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RarityEnum Rarity { get; set; } = 0;
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public DamageTypeEnum DamageType { get; set; } = 0;
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public AvatarBaseTypeEnum AvatarBaseType { get; set; }
//
//     public override int GetId()
//     {
//         return AvatarID;
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.AvatarConfigData.ContainsKey(AvatarID)) GameData.AvatarConfigData.Add(AvatarID, this);
//         JsonPath = null;
//     }
// }
