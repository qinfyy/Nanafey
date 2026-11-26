// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueAreaConfig.json")]
// public partial class RogueAreaConfigExcel : ExcelResource
// {
//     public int RogueAreaID { get; set; }
//     public int AreaProgress { get; set; }
//     public int Difficulty { get; set; }
//     public int FirstReward { get; set; }
//     public Dictionary<int, int> ScoreMap { get; set; } = [];
//
//     [JsonIgnore] public int MapId { get; set; }
//
//     [JsonIgnore] public Dictionary<int, RogueMapExcel> RogueMaps { get; set; } = [];
//
//     public override int GetId()
//     {
//         return RogueAreaID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueAreaConfigData.Add(RogueAreaID, this);
//
//         MapId = AreaProgress * 100 + Difficulty;
//     }
//
//     public override void AfterAllDone()
//     {
//         GameData.RogueMapData.TryGetValue(MapId, out var map);
//         if (map != null) RogueMaps = map;
//     }
// }
