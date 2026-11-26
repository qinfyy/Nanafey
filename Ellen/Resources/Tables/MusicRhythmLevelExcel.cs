// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MusicRhythmLevel.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MusicRhythmLevelExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MusicRhythmLevelExcel : ExcelTableBase<MusicRhythmLevelRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MusicRhythmLevel.json")]
// public partial class MusicRhythmLevelExcel : ExcelResource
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
//         GameData.MusicRhythmLevelData.Add(ID, this);
//     }
// }
