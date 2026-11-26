// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/FarmElementConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.FarmElementConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class FarmElementConfigExcel : ExcelTableBase<FarmElementConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("FarmElementConfig.json")]
// public partial class FarmElementConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int WorldLevel { get; set; }
//     public int MappingInfoID { get; set; }
//     public int StaminaCost { get; set; }
//     public int MaxChallengeCnt { get; set; }
//     public int StageID { get; set; }
//     public List<int> DropList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return StageID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.FarmElementConfigData[StageID] = this;
//     }
// }
