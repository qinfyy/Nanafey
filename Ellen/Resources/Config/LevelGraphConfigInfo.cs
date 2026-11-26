// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config;
//
// public partial class LevelGraphConfigInfo
// {
//     public List<LevelInitSequeceConfigInfo> OnInitSequece { get; set; } = [];
//     public List<LevelStartSequeceConfigInfo> OnStartSequece { get; set; } = [];
//
//     public static LevelGraphConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         LevelGraphConfigInfo info = new();
//         if (obj.ContainsKey(nameof(OnInitSequece)))
//             info.OnInitSequece = obj[nameof(OnInitSequece)]
//                 ?.Select(x => LevelInitSequeceConfigInfo.LoadFromJsonObject((x as JObject)!)).ToList() ?? [];
//         if (obj.ContainsKey(nameof(OnStartSequece)))
//             info.OnStartSequece = obj[nameof(OnStartSequece)]
//                 ?.Select(x => LevelStartSequeceConfigInfo.LoadFromJsonObject((x as JObject)!)).ToList() ?? [];
//         return info;
//     }
// }
