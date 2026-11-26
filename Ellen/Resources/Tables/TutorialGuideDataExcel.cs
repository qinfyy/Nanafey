// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/TutorialGuideData.bytes",
    "BakedConfig/ExcelOutput/TutorialGuideDataLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.TutorialGuideDataExcelTable", Verified = true, UnavailableReason = "")]
public sealed class TutorialGuideDataExcel : ExcelTableBase<TutorialGuideDataRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("TutorialGuideData.json")]
// public partial class TutorialGuideDataExcel : ExcelResource
// {
//     public int ID { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.TutorialGuideDataData.TryAdd(ID, this);
//     }
// }
