// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueAeon.json")]
// public partial class RogueAeonExcel : ExcelResource
// {
//     public int AeonID { get; set; }
//     public int RogueVersion { get; set; }
//
//     public int RogueBuffType { get; set; }
//     public int BattleEventBuffGroup { get; set; }
//     public int BattleEventEnhanceBuffGroup { get; set; }
//
//     public override int GetId()
//     {
//         return AeonID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueAeonData.Add(GetId(), this);
//     }
// }
