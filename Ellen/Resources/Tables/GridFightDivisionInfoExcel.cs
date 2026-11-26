// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightDivisionInfo.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AOOLNJNJEJF", Verified = true, UnavailableReason = "")]
public sealed class GridFightDivisionInfoExcel : ExcelTableBase<GridFightDivisionConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightDivisionInfo.json")]
// public partial class GridFightDivisionInfoExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint SeasonID { get; set; }
//     public uint Progress { get; set; }
//     public uint DivisionLevel { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightDivisionInfoData.TryAdd(ID, this);
//     }
// }
