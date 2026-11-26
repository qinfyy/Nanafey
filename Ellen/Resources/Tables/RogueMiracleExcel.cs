// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMiracle.json")]
// public partial class RogueMiracleExcel : ExcelResource
// {
//     public int MiracleID { get; set; }
//     public int MiracleDisplayID { get; set; }
//     public int UnlockHandbookMiracleID { get; set; }
//
//     [JsonIgnore] public HashName MiracleName { get; set; } = new();
//
//     [JsonIgnore] public string? Name { get; set; }
//
//     public override int GetId()
//     {
//         return MiracleID;
//     }
//
//     public override void AfterAllDone()
//     {
//         if (MiracleDisplayID != 0)
//             MiracleName = GameData.RogueMiracleDisplayData[MiracleDisplayID].MiracleName;
//         GameData.RogueMiracleData[MiracleID] = this;
//     }
// }
