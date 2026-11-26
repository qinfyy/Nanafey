// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightTraitBasicInfo.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "NDGCAKCCGIE", Verified = true, UnavailableReason = "")]
public sealed class GridFightTraitBasicInfoExcel : ExcelTableBase<GridFightTraitBaseConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightTraitBasicInfo.json")]
// public partial class GridFightTraitBasicInfoExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint SeasonID { get; set; }
//     public List<uint> TraitEffectList { get; set; } = [];
//     public List<uint> BEIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightTraitBasicInfoData.TryAdd(ID, this);
//     }
// }
