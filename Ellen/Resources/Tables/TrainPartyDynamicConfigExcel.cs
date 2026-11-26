// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
// 未在 4.7.51 Dump 中找到明确对应的原生表

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("TrainPartyDynamicConfig.json")]
// public partial class TrainPartyDynamicConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.TrainPartyDynamicConfigData.Add(ID, this);
//     }
// }
