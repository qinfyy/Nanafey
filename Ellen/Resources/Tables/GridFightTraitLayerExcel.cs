// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightTraitLayer.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "KOIPPHKMDPN", Verified = true, UnavailableReason = "")]
public sealed class GridFightTraitLayerExcel : ExcelTableBase<GridFightTraitLayerConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightTraitLayer.json")]
// public partial class GridFightTraitLayerExcel : ExcelResource
// {
//     public uint TraitID { get; set; }
//     public uint Layer { get; set; }
//     public uint MazebuffID { get; set; }
//
//     public override int GetId()
//     {
//         return (int)TraitID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightTraitLayerData.TryAdd(TraitID, []);
//         GameData.GridFightTraitLayerData[TraitID].TryAdd(Layer, this);
//     }
// }
