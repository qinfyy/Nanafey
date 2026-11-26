// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
// 未在 4.7.51 Dump 中找到明确对应的原生表

// 以下为暂停使用的旧表。
// using Ellen.Enums.Rogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("DialogueDynamicContent.json")]
// public partial class DialogueDynamicContentExcel : ExcelResource
// {
//     public int DynamicContentID { get; set; }
//     public int ArgID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public DialogueDynamicParamTypeEnum DynamicParamType { get; set; }
//
//     public List<int> DynamicParamList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return DynamicContentID;
//     }
//
//     public override void Loaded()
//     {
//         if (GameData.DialogueDynamicContentData.TryGetValue(DynamicContentID, out var value))
//             value.Add(ArgID, this);
//         else
//             GameData.DialogueDynamicContentData.Add(DynamicContentID,
//                 new Dictionary<int, DialogueDynamicContentExcel> { { ArgID, this } });
//     }
// }
