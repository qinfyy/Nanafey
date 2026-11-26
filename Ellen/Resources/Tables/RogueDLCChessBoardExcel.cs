// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// using Ellen.Resources.Config;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueDLCChessBoard.json")]
// public partial class RogueDLCChessBoardExcel : ExcelResource
// {
//     public int ChessBoardID { get; set; }
//     public string ChessBoardConfiguration { get; set; } = string.Empty;
//
//     [JsonIgnore] public RogueChestMapInfo? MapInfo { get; set; }
//
//     public override int GetId()
//     {
//         return ChessBoardID;
//     }
//
//     public override void Loaded()
//     {
//         if (ChessBoardID.ToString().StartsWith("201"))
//         {
//             var layer = int.Parse(ChessBoardID.ToString().Substring(3, 1));
//             if (!GameData.RogueSwarmChessBoardData.TryGetValue(layer, out var value))
//             {
//                 value = [];
//                 GameData.RogueSwarmChessBoardData[layer] = value;
//             }
//
//             value.Add(this);
//         }
//         else if (ChessBoardID.ToString().StartsWith("211"))
//         {
//             var layer = int.Parse(ChessBoardID.ToString().Substring(3, 1));
//             if (!GameData.RogueNousChessBoardData.TryGetValue(layer, out var value))
//             {
//                 value = [];
//                 GameData.RogueNousChessBoardData[layer] = value;
//             }
//
//             value.Add(this);
//         }
//     }
// }
