// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.RogueMagic;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMagicUnit.json")]
// public partial class RogueMagicUnitExcel : ExcelResource
// {
//     public int MagicUnitID { get; set; }
//     public int MagicUnitLevel { get; set; }
//     public RogueMagicUnitCategoryEnum MagicUnitCategory { get; set; }
//     public RogueMagicMountTypeEnum MagicUnitType { get; set; }
//
//     public int UnlockID { get; set; }
//
//     //public FixPoint UnitBasicPower{ get; set; }
//     public int MagicUnitMazeBuffID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueMagicStyleTypeEnum StyleType { get; set; }
//
//     //public TextID MagicUnitDesc { get; set; }
//     //public TextID MagicUnitSimpleDesc { get; set; }
//     public List<int> ExtraEffectID { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueMagicScepterFuncTypeEnum FuncType { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueMagicRangeTypeEnum LimitRange { get; set; }
//
//     [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
//     public List<RogueMagicRangeTypeEnum> AttachRangeTypeList { get; set; } = [];
//
//     [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
//     public List<RogueMagicEffectTypeEnum> EffectTypeList { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueMagicSpecialTypeEnum SpecialType { get; set; }
//
//     public bool IsPassiveUnit { get; set; }
//     public bool IsActiveUnit { get; set; }
//
//     public override int GetId()
//     {
//         return MagicUnitID * 100 + MagicUnitLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMagicUnitData.Add(GetId(), this);
//     }
// }
