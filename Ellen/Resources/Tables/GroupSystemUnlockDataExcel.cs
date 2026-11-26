// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GroupSystemUnlockData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "BMKKFOFEEID", Verified = true, UnavailableReason = "")]
public sealed class GroupSystemUnlockDataExcel : ExcelTableBase<GroupSystemUnlockDataRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GroupSystemUnlockData.json")]
// public partial class GroupSystemUnlockDataExcel : ExcelResource
// {
//     public int GroupSystemUnlockID { get; set; }
//     public int UnlockID { get; set; }
//
//     public override int GetId()
//     {
//         return GroupSystemUnlockID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GroupSystemUnlockDataData[GroupSystemUnlockID] = this;
//     }
// }
