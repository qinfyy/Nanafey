// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMazeBuff.json")]
// public partial class RogueMazeBuffExcel : ExcelResource
// {
//     [JsonIgnore] public string? Name;
//
//     public int ID { get; set; }
//     public int Lv { get; set; }
//     public int LvMax { get; set; }
//     public HashName BuffName { get; set; } = new();
//
//     public override int GetId()
//     {
//         return ID * 100 + Lv;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueMazeBuffData.Add(GetId(), this);
//     }
// }
