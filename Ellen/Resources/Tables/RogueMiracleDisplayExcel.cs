// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMiracleDisplay.json")]
// public partial class RogueMiracleDisplayExcel : ExcelResource
// {
//     public int MiracleDisplayID { get; set; }
//     public HashName MiracleName { get; set; } = new();
//
//     public override int GetId()
//     {
//         return MiracleDisplayID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMiracleDisplayData.Add(GetId(), this);
//     }
// }
