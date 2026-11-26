// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MusicRhythmTrack.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "NONEJFOPOIO", Verified = true, UnavailableReason = "")]
public sealed class MusicRhythmTrackExcel : ExcelTableBase<MusicRhythmTrackRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MusicRhythmTrack.json")]
// public partial class MusicRhythmTrackExcel : ExcelResource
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
//         GameData.MusicRhythmTrackData.Add(ID, this);
//     }
// }
