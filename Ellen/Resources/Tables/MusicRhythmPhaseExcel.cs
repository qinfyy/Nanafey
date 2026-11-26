// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MusicRhythmPhase.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "GKMAGBHJJJP", Verified = true, UnavailableReason = "")]
public sealed class MusicRhythmPhaseExcel : ExcelTableBase<MusicRhythmPhaseRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MusicRhythmPhase.json")]
// public partial class MusicRhythmPhaseExcel : ExcelResource
// {
//     public int Phase { get; set; }
//     public int SongID { get; set; }
//
//     public override int GetId()
//     {
//         return Phase;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MusicRhythmPhaseData.Add(Phase, this);
//     }
// }
