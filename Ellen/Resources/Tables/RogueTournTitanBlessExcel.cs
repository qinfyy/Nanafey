// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.Rogue;
// using Ellen.Enums.TournRogue;
// using Ellen.Proto;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournTitanBless.json")]
// public partial class RogueTournTitanBlessExcel : ExcelResource
// {
//     public int TitanBlessID { get; set; }
//     public int MazeBuffID { get; set; }
//     public int TitanBlessLevel { get; set; }
//     public int BlessRatio { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTitanTypeEnum TitanType { get; set; }
//
//     [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
//     public List<RogueTitanCategoryEnum> BlessBattleDisplayCategoryList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return TitanBlessID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournTitanBlessData.Add(TitanBlessID, this);
//     }
//
//     public object ToResultProto(RogueCommonActionResultSourceType select)
//     {
//         return new { Source = (int)select, TitanBlessID };
//     }
// }
