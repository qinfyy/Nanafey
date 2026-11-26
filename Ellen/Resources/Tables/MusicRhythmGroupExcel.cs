// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MusicRhythmGroup.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MusicRhythmGroupExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MusicRhythmGroupExcel : ExcelTableBase<MusicRhythmGroupRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MusicRhythmGroup.json")]
// public partial class MusicRhythmGroupExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int Index { get; set; }
//     public int Phase { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MusicRhythmGroupData.Add(ID, this);
//     }
// }
