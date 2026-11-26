// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Resources.Config.Rogue;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueNPC.json,RogueTournNPC.json", true)]
// public partial class RogueNPCExcel : ExcelResource
// {
//     public int RogueNPCID { get; set; }
//     public string NPCJsonPath { get; set; } = string.Empty;
//
//     [JsonIgnore] public RogueNPCConfigInfo? RogueNpcConfig { get; set; }
//
//     public override int GetId()
//     {
//         return RogueNPCID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueNPCData.TryAdd(RogueNPCID, this);
//     }
//
//     public bool CanUseInVer(int version)
//     {
//         return RogueNpcConfig != null;
//     }
// }
