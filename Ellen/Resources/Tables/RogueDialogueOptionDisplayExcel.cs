// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueDialogueOptionDisplay.json")]
// public partial class RogueDialogueOptionDisplayExcel : ExcelResource
// {
//     public int OptionDisplayID { get; set; }
//     public HashName OptionTitle { get; set; } = new();
//     public HashName OptionDesc { get; set; } = new();
//
//     public override int GetId()
//     {
//         return OptionDisplayID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueDialogueOptionDisplayData.Add(OptionDisplayID, this);
//     }
// }
