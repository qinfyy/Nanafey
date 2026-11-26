// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.TournRogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournWorkbenchFunc.json")]
// public partial class RogueTournWorkbenchFuncExcel : ExcelResource
// {
//     public int FuncID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournWorkbenchFuncTypeEnum FuncType { get; set; }
//
//     public override int GetId()
//     {
//         return FuncID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournWorkbenchFuncData.Add(FuncID, this);
//     }
// }
