// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournWorkbench.json")]
// public partial class RogueTournWorkbenchExcel : ExcelResource
// {
//     public int WorkbenchID { get; set; }
//     public List<int> FuncList { get; set; } = [];
//
//     [JsonIgnore] public List<RogueTournWorkbenchFuncExcel> Funcs { get; set; } = [];
//
//     public override int GetId()
//     {
//         return WorkbenchID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournWorkbenchData.Add(WorkbenchID, this);
//     }
//
//     public override void AfterAllDone()
//     {
//         foreach (var func in FuncList)
//             if (GameData.RogueTournWorkbenchFuncData.TryGetValue(func, out var funcExcel))
//                 Funcs.Add(funcExcel);
//     }
// }
