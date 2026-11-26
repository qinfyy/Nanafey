// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RogueNousDiceSurface.json")]
// public partial class RogueNousDiceSurfaceExcel : ExcelResource
// {
//     public int SurfaceID { get; set; }
//     public int ItemID { get; set; }
//     public int Sort { get; set; }
//     public int DiceActiveStage { get; set; }
//     public HashName SurfaceName { get; set; } = new();
//     public HashName SurfaceDesc { get; set; } = new();
//
//     public override int GetId()
//     {
//         return SurfaceID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RogueNousDiceSurfaceData[SurfaceID] = this;
//     }
// }
