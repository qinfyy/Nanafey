// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.Scene;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueWolfGunMiracleTarget.json")]
// public partial class RogueWolfGunMiracleTargetExcel : ExcelResource
// {
//     public int MiracleID { get; set; }
//     public int Basement { get; set; }
//     public int LayerMiddle { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GameModeTypeEnum GameMode { get; set; }
//
//     public override int GetId()
//     {
//         return MiracleID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueWolfGunMiracleTargetData.Add(MiracleID, this);
//     }
// }
