// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueNousMainStory.json")]
// public partial class RogueNousMainStoryExcel : ExcelResource
// {
//     public int StoryID { get; set; }
//     public int Layer { get; set; }
//     public int RogueNPCID { get; set; }
//     public int QuestID { get; set; }
//     public int StoryGroup { get; set; }
//
//     public override int GetId()
//     {
//         return StoryID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueNousMainStoryData.Add(GetId(), this);
//     }
// }
