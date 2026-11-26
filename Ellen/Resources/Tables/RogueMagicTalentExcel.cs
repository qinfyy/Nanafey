// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMagicTalent.json")]
// public partial class RogueMagicTalentExcel : ExcelResource
// {
//     public int TalentID { get; set; }
//     public int Level { get; set; }
//
//     public override int GetId()
//     {
//         return TalentID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMagicTalentData.Add(TalentID, this);
//     }
// }
