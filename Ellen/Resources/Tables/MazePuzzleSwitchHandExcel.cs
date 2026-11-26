// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MazePuzzleSwitchHand.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DMBCALGCKML", Verified = true, UnavailableReason = "")]
public sealed class MazePuzzleSwitchHandExcel : ExcelTableBase<MazePuzzleSwitchHandRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MazePuzzleSwitchHand.json")]
// public partial class MazePuzzleSwitchHandExcel : ExcelResource
// {
//     public int SwitchID { get; set; }
//     public int PlaneID { get; set; }
//     public int FloorID { get; set; }
//     public List<int> SwitchHandID { get; set; } = [];
//
//     public override int GetId()
//     {
//         return SwitchID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MazePuzzleSwitchHandData.Add(SwitchID, this);
//     }
// }
