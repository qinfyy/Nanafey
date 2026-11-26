// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueBonus.json")]
// public partial class RogueBonusExcel : ExcelResource
// {
//     public int BonusID { get; set; }
//     public int BonusEvent { get; set; }
//
//     public override int GetId()
//     {
//         return BonusID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueBonusData.Add(GetId(), this);
//     }
// }
