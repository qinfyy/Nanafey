// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/TutorialData.bytes",
    "BakedConfig/ExcelOutput/TutorialDataLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.TutorialDataExcelTable", Verified = true, UnavailableReason = "")]
public sealed class TutorialDataExcel : ExcelTableBase<TutorialDataRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("TutorialData.json")]
// public partial class TutorialDataExcel : ExcelResource
// {
//     public int TutorialID { get; set; }
//     public int Priority { get; set; }
//
//     public override int GetId()
//     {
//         return TutorialID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.TutorialDataData.TryAdd(TutorialID, this);
//     }
// }
