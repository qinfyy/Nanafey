// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MazeProp.bytes",
    "BakedConfig/ExcelOutput/MazePropLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.PropExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MazePropExcel : ExcelTableBase<PropRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Scene;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MazeProp.json")]
// public partial class MazePropExcel : ExcelResource
// {
//     public bool IsDoor;
//
//     public bool IsHpRecover;
//     public bool IsMpRecover;
//     public int ID { get; set; }
//     public HashName PropName { get; set; } = new();
//     public string JsonPath { get; set; } = "";
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public PropTypeEnum PropType { get; set; }
//
//     [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
//     public List<PropStateEnum> PropStateList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         if (JsonPath != "")
//         {
//             if (JsonPath.Contains("MPBox") || JsonPath.Contains("MPRecover"))
//                 IsMpRecover = true;
//             else if (JsonPath.Contains("HPBox") || JsonPath.Contains("HPRecover"))
//                 IsHpRecover = true;
//             else if (JsonPath.Contains("_Door_")) IsDoor = true;
//         }
//
//         GameData.MazePropData.Add(ID, this);
//     }
// }
