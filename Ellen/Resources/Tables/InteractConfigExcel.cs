// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/InteractConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.InteractExcelTable", Verified = true, UnavailableReason = "")]
public sealed class InteractConfigExcel : ExcelTableBase<InteractRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Scene;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("InteractConfig.json")]
// public partial class InteractConfigExcel : ExcelResource
// {
//     public int InteractID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public PropStateEnum SrcState { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public PropStateEnum TargetState { get; set; } = PropStateEnum.Closed;
//
//     public override int GetId()
//     {
//         return InteractID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.InteractConfigData.Add(InteractID, this);
//     }
// }
