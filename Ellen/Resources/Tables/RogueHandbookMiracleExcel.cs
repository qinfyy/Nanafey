// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueHandbookMiracle.json")]
// public partial class RogueHandbookMiracleExcel : ExcelResource
// {
//     public int MiracleHandbookID { get; set; }
//     public int MiracleReward { get; set; }
//
//     public List<int> MiracleTypeList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return MiracleHandbookID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueHandbookMiracleData.Add(GetId(), this);
//     }
// }
