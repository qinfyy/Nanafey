// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Enums.RogueMagic;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMagicArea.json")]
// public partial class RogueMagicAreaExcel : ExcelResource
// {
//     public int AreaID { get; set; }
//     public int ExtraLayerID { get; set; }
//     public List<int> LayerIDList { get; set; } = [];
//     public List<int> DifficultyIDList { get; set; } = [];
//     public int FirstReward { get; set; }
//     public int AreaIndex { get; set; }
//     public int UnlockID { get; set; }
//     public bool IsHard { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public RogueMagicAreaGroupIDEnum AreaGroupID { get; set; }
//
//     public override int GetId()
//     {
//         return AreaID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMagicAreaData.Add(AreaID, this);
//     }
// }
