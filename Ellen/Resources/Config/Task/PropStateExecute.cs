// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.Scene;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config.Task;
//
// public partial class PropStateExecute : TaskConfigInfo
// {
//     public TargetEvaluator TargetType { get; set; } = new UnknownTargetEvaluator();
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public PropStateEnum State { get; set; } = PropStateEnum.Closed;
//
//     public List<TaskConfigInfo> Execute { get; set; } = [];
//
//     public new static TaskConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         var info = new PropStateExecute
//         {
//             Type = obj[nameof(Type)]!.ToObject<string>()!
//         };
//
//         if (obj.ContainsKey(nameof(TargetType)))
//         {
//             var targetType = obj[nameof(TargetType)] as JObject;
//             var classType =
//                 System.Type.GetType(
//                     $"Ellen.Resources.Config.Task.{targetType?["Type"]?.ToString().Replace("RPG.GameCore.", "")}");
//             classType ??= System.Type.GetType("Ellen.Resources.Config.Task.UnknownTargetEvaluator");
//             info.TargetType = (targetType!.ToObject(classType!) as TargetEvaluator)!;
//         }
//
//         if (obj.ContainsKey(nameof(State)))
//             info.State = obj[nameof(State)]?.ToObject<PropStateEnum>() ?? PropStateEnum.Closed;
//
//         foreach (var item in
//                  obj[nameof(Execute)]?.Select(x => TaskConfigInfo.LoadFromJsonObject((x as JObject)!)) ?? [])
//             info.Execute.Add(item);
//
//         return info;
//     }
// }
