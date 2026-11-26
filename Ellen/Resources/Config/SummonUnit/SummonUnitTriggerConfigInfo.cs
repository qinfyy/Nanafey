// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json.Linq;
//
// namespace Ellen.Resources.Config.SummonUnit;
//
// public partial class SummonUnitTriggerConfigInfo
// {
//     //public UnitHintTriggerConfig HintTrigger;
//     //public PropSoundConfig SoundTrigger;
//     public List<UnitCustomTriggerConfigInfo> CustomTriggers { get; set; } = [];
//
//     public static SummonUnitTriggerConfigInfo LoadFromJsonObject(JObject obj)
//     {
//         SummonUnitTriggerConfigInfo info = new();
//         if (obj.ContainsKey(nameof(CustomTriggers)))
//             info.CustomTriggers = obj[nameof(CustomTriggers)]
//                 ?.Select(x => UnitCustomTriggerConfigInfo.LoadFromJsonObject((x as JObject)!)).ToList() ?? [];
//         return info;
//     }
// }
