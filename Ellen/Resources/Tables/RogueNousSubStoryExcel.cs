// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueNousSubStory.json")]
// public partial class RogueNousSubStoryExcel : ExcelResource
// {
//     public int StoryID { get; set; }
//     public int Layer { get; set; }
//     public int MaxNousValue { get; set; }
//     public List<int> NextIDList { get; set; } = [];
//     public int RequireArea { get; set; }
//
//     public override int GetId()
//     {
//         return StoryID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueNousSubStoryData.Add(GetId(), this);
//     }
// }
