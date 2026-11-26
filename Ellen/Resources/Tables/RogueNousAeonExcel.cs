// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueNousAeon.json")]
// public partial class RogueNousAeonExcel : ExcelResource
// {
//     public int AeonID { get; set; }
//     public int RogueBuffType { get; set; }
//     public List<int> EffectParam1 { get; set; } = [];
//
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
//         GameData.RogueNousAeonData[AeonID] = this;
//     }
// }
