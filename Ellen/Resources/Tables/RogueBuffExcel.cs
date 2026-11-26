// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Resources.Custom;
// using Ellen.Enums.Rogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueBuff.json")]
// public partial class RogueBuffExcel : BaseRogueBuffExcel
// {
//     public int AeonID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueBuffAeonTypeEnum BattleEventBuffType { get; set; } = RogueBuffAeonTypeEnum.Normal;
//
//     public bool IsAeonBuff => BattleEventBuffType != RogueBuffAeonTypeEnum.Normal;
//
//     public override void Loaded()
//     {
//         GameData.RogueBuffData.Add(GetId(), this);
//
//         if (BattleEventBuffType == RogueBuffAeonTypeEnum.BattleEventBuff)
//         {
//             GameData.RogueAeonBuffData.Add(AeonID, this);
//         }
//         else if (BattleEventBuffType == RogueBuffAeonTypeEnum.BattleEventBuffEnhance)
//         {
//             if (GameData.RogueAeonEnhanceData.TryGetValue(AeonID, out var aeonBuff))
//                 aeonBuff.Add(this);
//             else
//                 GameData.RogueAeonEnhanceData.Add(AeonID, [this]);
//         }
//     }
// }
