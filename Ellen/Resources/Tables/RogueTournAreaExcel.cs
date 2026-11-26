// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.TournRogue;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournArea.json")]
// public partial class RogueTournAreaExcel : ExcelResource
// {
//     public List<int> MonsterDisplayItemList { get; set; } = [];
//     public List<int> LayerIDList { get; set; } = [];
//     public List<int> DifficultyIDList { get; set; } = [];
//     public int WorldLevelLimit { get; set; }
//     public int FirstReward { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournDifficultyTypeEnum Difficulty { get; set; }
//
//     public int ExpScoreID { get; set; }
//     public int UnlockID { get; set; }
//     public int AreaID { get; set; }
//     public int DivisionLevel { get; set; }
//     public HashName AreaNameID { get; set; } = new();
//     public bool IsHard { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournModeEnum TournMode { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueTournAreaGroupIDEnum AreaGroupID { get; set; }
//
//     public override int GetId()
//     {
//         return AreaID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournAreaData.TryAdd(AreaID, this);
//     }
// }
