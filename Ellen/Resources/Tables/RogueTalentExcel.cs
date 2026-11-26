// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTalent.json")]
// public partial class RogueTalentExcel : ExcelResource
// {
//     public int TalentID { get; set; }
//     public bool IsImportant { get; set; }
//
//     public override int GetId()
//     {
//         return TalentID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTalentData.Add(GetId(), this);
//     }
// }
