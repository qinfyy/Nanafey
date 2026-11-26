// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ExpeditionData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ExpeditionDataExcelTable", Verified = true, UnavailableReason = "")]
public sealed class ExpeditionDataExcel : ExcelTableBase<ExpeditionDataRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ExpeditionData.json")]
// public partial class ExpeditionDataExcel : ExcelResource
// {
//     public int ExpeditionID { get; set; }
//     public int GroupID { get; set; }
//     public int UnlockMission { get; set; }
//
//     public override int GetId()
//     {
//         return ExpeditionID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ExpeditionDataData[ExpeditionID] = this;
//     }
// }
