// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/StroyLineTrialAvatarData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AKNNDLGJHDK", Verified = true, UnavailableReason = "")]
public sealed class StroyLineTrialAvatarDataExcel : ExcelTableBase<StroyLineTrialAvatarDataRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("StroyLineTrialAvatarData.json")]
// public partial class StroyLineTrialAvatarDataExcel : ExcelResource
// {
//     public int StoryLineID { get; set; }
//     public List<int> TrialAvatarList { get; set; } = [];
//     public List<int> InitTrialAvatarList { get; set; } = [];
//     public int CaptainAvatarID { get; set; }
//
//     public override int GetId()
//     {
//         return StoryLineID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.StroyLineTrialAvatarDataData[StoryLineID] = this;
//     }
// }
