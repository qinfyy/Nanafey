// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config.Task;
//
// public partial class ByAnd : PredicateConfigInfo
// {
//     public List<PredicateConfigInfo> PredicateList { get; set; } = [];
//
//     public new static PredicateConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         var info = new ByAnd
//         {
//             Type = obj[nameof(Type)]!.ToObject<string>()!
//         };
//
//         foreach (var item in
//                  obj[nameof(PredicateList)]?.Select(x => PredicateConfigInfo.LoadFromJsonObject((x as JObject)!)) ?? [])
//             info.PredicateList.Add(item);
//
//         return info;
//     }
// }
