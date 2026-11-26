// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.Rogue;
// using Ellen.Enums.TournRogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournRoom.json")]
// public partial class RogueTournRoomExcel : ExcelResource
// {
//     public uint RogueRoomID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournRoomTypeEnum RogueRoomType { get; set; }
//
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournModeEnum RogueTournMode { get; set; }
//
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournVariantTypeEnum VariantType { get; set; }
//
//
//     public override int GetId()
//     {
//         return (int)RogueRoomID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournRoomData.Add(RogueRoomID, this);
//     }
// }
