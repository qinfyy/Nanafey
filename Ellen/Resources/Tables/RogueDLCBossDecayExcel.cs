// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.Rogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueDLCBossDecay.json")]
// public partial class RogueDLCBossDecayExcel : ExcelResource
// {
//     public int BossDecayID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public BossDecayEffectTypeEnum EffectType { get; set; }
//
//     public List<int> EffectParamList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return BossDecayID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueDLCBossDecayData.Add(GetId(), this);
//     }
// }
