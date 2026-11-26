// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightEquipment.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "FCKDAJOBMFK", Verified = true, UnavailableReason = "")]
public sealed class GridFightEquipmentExcel : ExcelTableBase<GridFightEquipConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightEquipment.json")]
// public partial class GridFightEquipmentExcel : ExcelResource
// {
//     public uint ID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightEquipmentTypeEnum EquipType { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightEquipCategoryEnum EquipCategory { get; set; }
//
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightEquipDressTypeEnum DressRule { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightEquipFuncTypeEnum EquipFunc { get; set; }
//
//     public List<uint> EquipFuncParamList { get; set; } = [];
//     public List<GridFightRatioValue> ParamList { get; set; } = [];
//     public List<uint> DressRuleParamList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightEquipmentData.TryAdd(ID, this);
//     }
// }
