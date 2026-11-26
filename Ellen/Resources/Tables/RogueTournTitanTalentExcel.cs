// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.TournRogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournTitanTalent.json")]
// public partial class RogueTournTitanTalentExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int PreID { get; set; }
//     public int Level { get; set; }
//     public List<MappingInfoItem> Cost { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTitanTypeEnum RogueTitanType { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournTitanTalentData.Add(ID, this);
//     }
// }
