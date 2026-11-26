// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/SummonUnitData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "LIIKKFCKALK", Verified = true, UnavailableReason = "")]
public sealed class SummonUnitDataExcel : ExcelTableBase<SummonUnitDataRow>;

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config.SummonUnit;
// using Ellen.Enums.Avatar;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("SummonUnitData.json")]
// public partial class SummonUnitDataExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public string JsonPath { get; set; } = "";
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public SummonUnitUniqueGroupEnum UniqueGroup { get; set; }
//
//     public bool DestroyOnEnterBattle { get; set; }
//     public bool RemoveMazeBuffOnDestroy { get; set; }
//
//     public bool IsClient { get; set; }
//
//     public SummonUnitConfigInfo? ConfigInfo { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.SummonUnitDataData[ID] = this;
//     }
// }
