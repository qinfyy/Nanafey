// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/PetConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DHMLPJHPEEK", Verified = true, UnavailableReason = "")]
public sealed class PetExcel : ExcelTableBase<IMFPIFAMEHE>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("PetConfig.json")]
// public partial class PetExcel : ExcelResource
// {
//     public int PetID { get; set; }
//     public int PetItemID { get; set; }
//     public int SummonUnitID { get; set; }
//
//     public override int GetId()
//     {
//         return PetID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.PetData.Add(PetID, this);
//     }
// }
