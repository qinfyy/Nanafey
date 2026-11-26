// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightPortalBuff.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "HGIGNNBCADC", Verified = true, UnavailableReason = "")]
public sealed class GridFightPortalBuffExcel : ExcelTableBase<GridFightPortalBuffConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightPortalBuff.json")]
// public partial class GridFightPortalBuffExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public bool IfInBook { get; set; }
//     public List<FixedValueInfo<uint>> EffectParamList { get; set; } = [];
//     public List<uint> ShowBonusIDList { get; set; } = [];
//     public List<uint> PortalGameRefTrait { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightPortalBuffData.TryAdd(ID, this);
//     }
// }
