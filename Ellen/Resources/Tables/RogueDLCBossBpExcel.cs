// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueDLCBossBp.json")]
// public partial class RogueDLCBossBpExcel : ExcelResource
// {
//     public int BossBpID { get; set; }
//     public List<BossAndFloorInfo> MonsterAndFloorList { get; set; } = [];
//     public List<int> BossDecayList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return BossBpID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueDLCBossBpData.Add(BossBpID, this);
//     }
// }
//
// public partial class BossAndFloorInfo
// {
//     [JsonProperty("LKPOGAKCEMO")] public int MonsterId { get; set; }
// }
