// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueNousDiceBranch.json")]
// public partial class RogueNousDiceBranchExcel : ExcelResource
// {
//     public int BranchID { get; set; }
//     public int DefaultUltraSurface { get; set; }
//     public List<int> DefaultCommonSurfaceList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return BranchID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueNousDiceBranchData[BranchID] = this;
//     }
//
//     public List<int> GetDefaultSurfaceList()
//     {
//         var list = new List<int>
//         {
//             DefaultUltraSurface
//         };
//         list.AddRange(DefaultCommonSurfaceList);
//
//         return list;
//     }
// }
