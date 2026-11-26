// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMap.json")]
// public partial class RogueMapExcel : ExcelResource
// {
//     public int RogueMapID { get; set; }
//     public int SiteID { get; set; }
//     public bool IsStart { get; set; }
//     public double PosX { get; set; }
//     public double PosY { get; set; }
//
//     public List<int> NextSiteIDList { get; set; } = [];
//     public List<int> LevelList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return RogueMapID * 1000 + SiteID;
//     }
//
//     public override void Loaded()
//     {
//         if (GameData.RogueMapData.TryGetValue(RogueMapID, out var map))
//             map.Add(SiteID, this);
//         else
//             GameData.RogueMapData.Add(RogueMapID, new Dictionary<int, RogueMapExcel> { { SiteID, this } });
//     }
// }
