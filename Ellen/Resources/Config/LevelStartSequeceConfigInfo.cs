// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Resources.Config.Task;
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config;
//
// public partial class LevelStartSequeceConfigInfo
// {
//     public List<TaskConfigInfo> TaskList { get; set; } = [];
//     public bool IsLoop { get; set; }
//     public int Order { get; set; }
//
//     public static LevelStartSequeceConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         LevelStartSequeceConfigInfo info = new();
//         if (obj.ContainsKey(nameof(TaskList)))
//             info.TaskList = obj[nameof(TaskList)]?.Select(x => TaskConfigInfo.LoadFromJsonObject((x as JObject)!))
//                 .ToList() ?? [];
//
//         if (obj.ContainsKey(nameof(IsLoop))) info.IsLoop = obj[nameof(IsLoop)]?.Value<bool>() ?? false;
//
//         if (obj.ContainsKey(nameof(Order))) info.Order = obj[nameof(Order)]?.Value<int>() ?? 0;
//         return info;
//     }
// }
