// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json;
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config.Task;
//
// public abstract partial class PredicateConfigInfo : TaskConfigInfo
// {
//     public bool Inverse { get; set; } = false;
//
//     public new static PredicateConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         var type = obj[nameof(Type)]!.ToObject<string>()!;
//         var typeStr = type.Replace("RPG.GameCore.", "");
//         var className = "Ellen.Resources.Config.Task." + typeStr;
//
//         switch (typeStr)
//         {
//             case "AdvByContainBehaviorFlag":
//                 return AdvByContainBehaviorFlag.LoadFromJsonObject(obj);
//             case "ByIsContainAdventureModifier":
//                 return ByIsContainAdventureModifier.LoadFromJsonObject(obj);
//             case "ByAnd":
//                 return ByAnd.LoadFromJsonObject(obj);
//         }
//
//         var typeClass = System.Type.GetType(className);
//         PredicateConfigInfo info = typeClass != null
//             ? (PredicateConfigInfo)obj.ToObject(typeClass)!
//             : JsonConvert.DeserializeObject<UnknownPredicateConfigInfo>(obj.ToString())!;
//         info.Type = type;
//         return info;
//     }
// }
//
// /// <summary>Concrete fallback for unknown/base predicate entries (replaces the former concrete PredicateConfigInfo).</summary>
// public partial class UnknownPredicateConfigInfo : PredicateConfigInfo;
