// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueRoom.json")]
// public partial class RogueRoomExcel : ExcelResource
// {
//     public int RogueRoomID { get; set; }
//     public int RogueRoomType { get; set; }
//     public int MapEntrance { get; set; }
//     public int GroupID { get; set; }
//     public Dictionary<int, int> GroupWithContent { get; set; } = [];
//
//     public override int GetId()
//     {
//         return RogueRoomID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueRoomData.Add(RogueRoomID, this);
//     }
// }
