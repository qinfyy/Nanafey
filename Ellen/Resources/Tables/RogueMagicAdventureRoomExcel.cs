// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.Rogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMagicAdventureRoom.json")]
// public partial class RogueMagicAdventureRoomExcel : ExcelResource
// {
//     public int ParamGroupID { get; set; }
//     public int RoomID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueAdventureGameplayTypeEnum AdventureType { get; set; }
//
//     public override int GetId()
//     {
//         return RoomID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMagicAdventureRoomData.Add(RoomID, this);
//     }
// }
