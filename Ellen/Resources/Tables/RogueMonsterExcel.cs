// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMonster.json")]
// public partial class RogueMonsterExcel : ExcelResource
// {
//     public int RogueMonsterID { get; set; }
//     public int NpcMonsterID { get; set; }
//     public int EventID { get; set; }
//
//     public override int GetId()
//     {
//         return RogueMonsterID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMonsterData.Add(RogueMonsterID, this);
//     }
// }
