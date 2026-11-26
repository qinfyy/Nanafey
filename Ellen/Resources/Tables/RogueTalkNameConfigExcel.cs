// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTalkNameConfig.json")]
// public partial class RogueTalkNameConfigExcel : ExcelResource
// {
//     public int TalkNameID { get; set; }
//     public HashName Name { get; set; } = new();
//
//     public override int GetId()
//     {
//         return TalkNameID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTalkNameConfigData.Add(TalkNameID, this);
//     }
// }
