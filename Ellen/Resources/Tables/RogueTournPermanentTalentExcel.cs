// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournPermanentTalent.json")]
// public partial class RogueTournPermanentTalentExcel : ExcelResource
// {
//     public int TalentID { get; set; }
//     public List<int> NextTalentIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return TalentID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournPermanentTalentData.TryAdd(TalentID, this);
//     }
// }
