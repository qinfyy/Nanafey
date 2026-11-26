// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RelicExpType.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.RelicExpTypeExcelTable", Verified = true, UnavailableReason = "")]
public sealed class RelicExpTypeExcel : ExcelTableBase<RelicExpTypeRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RelicExpType.json")]
// public partial class RelicExpTypeExcel : ExcelResource
// {
//     public int TypeID { get; set; }
//     public int Level { get; set; }
//     public int Exp { get; set; }
//
//     public override int GetId()
//     {
//         return TypeID * 100 + Level;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RelicExpTypeData.Add(GetId(), this);
//     }
// }
