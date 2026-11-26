// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightTraitEffectLayerPa.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "LJIFLLIPNLI", Verified = true, UnavailableReason = "")]
public sealed class GridFightTraitEffectLayerPaExcel : ExcelTableBase<GridFightTraitEffectLayerParamConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightTraitEffectLayerPa.json")]
// public partial class GridFightTraitEffectLayerPaExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint Layer { get; set; }
//     public List<FixedValueInfo<double>> EffectParamList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightTraitEffectLayerPaData.TryAdd(ID, []);
//         GameData.GridFightTraitEffectLayerPaData[ID][Layer] = this;
//     }
// }
