// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config.Task;
//
// public partial class AdventureModifyTeamPlayerSP : TaskConfigInfo
// {
//     public TargetEvaluator SpecifyTargetType { get; set; } = new UnknownTargetEvaluator();
//     public DynamicFloat ModifyValue { get; set; } = new();
//     public bool ClientUseGMCommand { get; set; }
//
//     public new static TaskConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         var info = new AdventureModifyTeamPlayerSP
//         {
//             Type = obj[nameof(Type)]!.ToObject<string>()!
//         };
//
//         // SpecifyTargetType is polymorphic (TargetEvaluator), so it needs the same manual
//         // concrete-type resolution AddMazeBuff uses; default ToObject can't bind the abstract base.
//         if (obj.TryGetValue(nameof(SpecifyTargetType), out var value))
//         {
//             var targetType = value as JObject;
//             var classType =
//                 System.Type.GetType(
//                     $"Ellen.Resources.Config.Task.{targetType?["Type"]?.ToString().Replace("RPG.GameCore.", "")}");
//             classType ??= System.Type.GetType("Ellen.Resources.Config.Task.UnknownTargetEvaluator");
//             info.SpecifyTargetType = (targetType!.ToObject(classType!) as TargetEvaluator)!;
//         }
//
//         if (obj.TryGetValue(nameof(ModifyValue), out value)) info.ModifyValue = value.ToObject<DynamicFloat>()!;
//         if (obj.TryGetValue(nameof(ClientUseGMCommand), out value)) info.ClientUseGMCommand = value.ToObject<bool>();
//
//         return info;
//     }
// }
