// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Resources.Config.Task;
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config;
//
// public partial class LevelInitSequeceConfigInfo
// {
//     public List<TaskConfigInfo> TaskList { get; set; } = [];
//
//     public static LevelInitSequeceConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         LevelInitSequeceConfigInfo info = new();
//         if (obj.ContainsKey(nameof(TaskList)))
//             info.TaskList = obj[nameof(TaskList)]?.Select(x => TaskConfigInfo.LoadFromJsonObject((x as JObject)!))
//                 .ToList() ?? [];
//         return info;
//     }
// }
