// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournHandbookMiracle.json")]
// public partial class RogueTournHandbookMiracleExcel : ExcelResource
// {
//     public int HandbookMiracleID { get; set; }
//     public int MiracleDisplayID { get; set; }
//
//     public override int GetId()
//     {
//         return HandbookMiracleID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournHandbookMiracleData.TryAdd(GetId(), this);
//     }
// }
