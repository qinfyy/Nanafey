// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MarbleMatchInfo.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MarbleMatchInfoConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MarbleMatchInfoExcel : ExcelTableBase<MarbleMatchInfoConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MarbleMatchInfo.json")]
// public partial class MarbleMatchInfoExcel : ExcelResource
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
//         GameData.MarbleMatchInfoData.Add(ID, this);
//     }
// }
