// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/SpecialAvatar.bytes",
    "BakedConfig/ExcelOutputGameCore/SpecialAvatarLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.SpecialAvatarExcelTable", Verified = true, UnavailableReason = "")]
public sealed class SpecialAvatarExcel : ExcelTableBase<SpecialAvatarRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("SpecialAvatar.json")]
// public partial class SpecialAvatarExcel : ExcelResource
// {
//     public int SpecialAvatarID { get; set; }
//     public int WorldLevel { get; set; }
//     public int AvatarID { get; set; }
//     public int PlayerID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public SpecialAvatarTypeEnum Type { get; set; }
//
//     public int Level { get; set; }
//     public int Promotion { get; set; }
//     public int Rank { get; set; }
//     public int EquipmentID { get; set; }
//     public int EquipmentLevel { get; set; }
//     public int EquipmentPromotion { get; set; }
//     public int EquipmentRank { get; set; }
//     public int RelicPropertyType { get; set; }
//     public int RelicPropertyTypeExtra { get; set; }
//
//     public override int GetId()
//     {
//         return SpecialAvatarID * 10 + WorldLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.SpecialAvatarData[GetId()] = this;
//     }
//
//     public override void AfterAllDone()
//     {
//     }
// }
