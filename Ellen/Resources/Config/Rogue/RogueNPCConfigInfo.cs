// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.Rogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Config.Rogue;
//
// public partial class RogueNPCConfigInfo
// {
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueDialogueTypeEnum DialogueType { get; set; }
//
//     public List<RogueNPCDialogueConfigInfo> DialogueList { get; set; } = [];
//
//     public void Loaded()
//     {
//         if (DialogueList.Count == 0) return;
//
//         foreach (var info in DialogueList) info.Loaded();
//     }
// }
