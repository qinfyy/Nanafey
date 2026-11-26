// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config.Task;
//
// public partial class ByIsContainAdventureModifier : PredicateConfigInfo
// {
//     public TargetEvaluator TargetType { get; set; } = new UnknownTargetEvaluator();
//     public string ModifierName { get; set; } = "";
//
//     public new static PredicateConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         var info = new ByIsContainAdventureModifier
//         {
//             Type = obj[nameof(Type)]!.ToObject<string>()!
//         };
//
//         if (obj.TryGetValue(nameof(TargetType), out var value))
//         {
//             var targetType = value as JObject;
//             var classType =
//                 System.Type.GetType(
//                     $"Ellen.Resources.Config.Task.{targetType?["Type"]?.ToString().Replace("RPG.GameCore.", "")}");
//             classType ??= System.Type.GetType("Ellen.Resources.Config.Task.UnknownTargetEvaluator");
//             info.TargetType = (targetType!.ToObject(classType!) as TargetEvaluator)!;
//         }
//
//         if (obj.TryGetValue(nameof(ModifierName), out value)) info.ModifierName = value.ToObject<string>()!;
//
//         return info;
//     }
// }
