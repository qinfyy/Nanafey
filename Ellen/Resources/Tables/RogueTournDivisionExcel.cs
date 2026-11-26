// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournDivision.json")]
// public partial class RogueTournDivisionExcel : ExcelResource
// {
//     public int DivisionLevel { get; set; }
//     public int DivisionProgress { get; set; }
//
//     public override int GetId()
//     {
//         return DivisionLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournDivisionData.Add(DivisionLevel, this);
//     }
// }
