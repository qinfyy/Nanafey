// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueDialogueDynamicDisplay.json")]
// public partial class RogueDialogueDynamicDisplayExcel : ExcelResource
// {
//     public int DisplayID { get; set; }
//     public HashName ContentText { get; set; } = new();
//
//     public override int GetId()
//     {
//         return DisplayID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueDialogueDynamicDisplayData.Add(DisplayID, this);
//     }
// }
