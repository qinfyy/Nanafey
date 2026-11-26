// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueMagicLayerRoom.json")]
// public partial class RogueMagicLayerRoomExcel : ExcelResource
// {
//     public int LayerID { get; set; }
//     public int RoomIndex { get; set; }
//
//     public override int GetId()
//     {
//         return LayerID * 100 + RoomIndex;
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.RogueMagicLayerIdRoomCountDict.TryAdd(LayerID, 1))
//             GameData.RogueMagicLayerIdRoomCountDict[LayerID]++;
//     }
// }
