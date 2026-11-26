// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/CocoonConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.CocoonExcelTable", Verified = true, UnavailableReason = "")]
public sealed class CocoonConfigExcel : ExcelTableBase<CocoonRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("CocoonConfig.json")]
// public partial class CocoonConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int MappingInfoID { get; set; }
//     public int WorldLevel { get; set; }
//     public int PropID { get; set; }
//     public int StaminaCost { get; set; }
//     public int MaxWave { get; set; }
//     public List<int> StageIDList { get; set; } = [];
//     public List<int> DropList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID * 100 + WorldLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.CocoonConfigData.Add(GetId(), this);
//     }
// }
