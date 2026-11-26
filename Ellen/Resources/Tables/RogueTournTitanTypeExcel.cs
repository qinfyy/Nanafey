// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.TournRogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournTitanType.json")]
// public partial class RogueTournTitanTypeExcel : ExcelResource
// {
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTitanTypeEnum RogueTitanType { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTitanCategoryEnum RogueTitanCategory { get; set; }
//
//     public override int GetId()
//     {
//         return (int)RogueTitanType;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournTitanTypeData.Add(RogueTitanType, this);
//     }
// }
