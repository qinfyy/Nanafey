// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MatchThreeBird.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "LPLLHCHNFND", Verified = true, UnavailableReason = "")]
public sealed class MatchThreeBirdExcel : ExcelTableBase<MatchThreeBirdRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MatchThreeBird.json")]
// public partial class MatchThreeBirdExcel : ExcelResource
// {
//     public int UnlockLevel { get; set; }
//     public int BirdID { get; set; }
//     public int GuideID { get; set; }
//     public int SkillID { get; set; }
//
//     public override int GetId()
//     {
//         return BirdID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MatchThreeBirdData.TryAdd(BirdID, this);
//     }
// }
