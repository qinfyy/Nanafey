// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
// 未在 4.7.51 Dump 中找到明确对应的原生表

// 以下为暂停使用的旧表。
// using Ellen.Enums.Rogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("DialogueEvent.json")]
// public partial class DialogueEventExcel : ExcelResource
// {
//     public int EventID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public DialogueEventTypeEnum RogueEffectType { get; set; }
//
//     public List<int> RogueEffectParamList { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public DialogueEventCostTypeEnum CostType { get; set; }
//
//     public List<int> CostParamList { get; set; } = [];
//
//     public int DynamicContentID { get; set; }
//     public int DescValue { get; set; }
//
//     public override int GetId()
//     {
//         return EventID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.DialogueEventData.Add(EventID, this);
//     }
// }
