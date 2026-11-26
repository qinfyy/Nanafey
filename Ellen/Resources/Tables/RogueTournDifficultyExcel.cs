// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueTournDifficulty.json")]
// public partial class RogueTournDifficultyExcel : ExcelResource
// {
//     public int DifficultyID { get; set; }
//     public List<int> DifficultyCutList { get; set; } = [];
//     public List<int> DifficultyLevelGroup { get; set; } = [];
//     public List<int> LevelList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return DifficultyID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueTournDifficultyData.Add(GetId(), this);
//     }
// }
