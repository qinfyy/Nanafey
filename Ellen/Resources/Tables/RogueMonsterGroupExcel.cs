// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMonsterGroup.json")]
// public partial class RogueMonsterGroupExcel : ExcelResource
// {
//     public Dictionary<string, double> RogueMonsterListAndWeight { get; set; } = [];
//     public int RogueMonsterGroupID { get; set; }
//     public int EliteGroup { get; set; }
//
//     public override int GetId()
//     {
//         return RogueMonsterGroupID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMonsterGroupData.Add(GetId(), this);
//     }
// }
