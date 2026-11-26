// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.TournRogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournMiracle.json")]
// public partial class RogueTournMiracleExcel : ExcelResource
// {
//     public int MiracleID { get; set; }
//     public int MiracleDisplayID { get; set; }
//     public int HandbookMiracleID { get; set; }
//     public int MiracleEffectDisplayID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournModeEnum TournMode { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournMiracleCategoryEnum MiracleCategory { get; set; }
//
//     public override int GetId()
//     {
//         return MiracleID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournMiracleData.TryAdd(MiracleID, this);
//     }
// }
