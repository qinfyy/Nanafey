// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueHandBookEvent.json")]
// public partial class RogueHandBookEventExcel : ExcelResource
// {
//     public int EventHandbookID { get; set; }
//     public HashName EventTitle { get; set; } = new();
//
//     public int EventReward { get; set; }
//     public List<int> EventTypeList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return EventHandbookID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueHandBookEventData.Add(GetId(), this);
//     }
// }
