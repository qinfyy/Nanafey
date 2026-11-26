// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.RogueMagic;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMagicRoom.json")]
// public partial class RogueMagicRoomExcel : ExcelResource
// {
//     public int RogueRoomID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueMagicRoomTypeEnum RogueRoomType { get; set; }
//
//
//     public override int GetId()
//     {
//         return RogueRoomID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMagicRoomData.Add(RogueRoomID, this);
//     }
// }
