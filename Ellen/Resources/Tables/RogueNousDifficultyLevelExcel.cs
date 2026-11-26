// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueNousDifficultyLevel.json")]
// public partial class RogueNousDifficultyLevelExcel : ExcelResource
// {
//     public int DifficultyID { get; set; }
//
//     public override int GetId()
//     {
//         return DifficultyID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueNousDifficultyLevelData[DifficultyID] = this;
//     }
// }
