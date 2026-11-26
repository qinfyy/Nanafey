// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/HeartDialScript.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AKPKLPEMLND", Verified = true, UnavailableReason = "")]
public sealed class HeartDialScriptExcel : ExcelTableBase<HeartDialScriptRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Mission;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("HeartDialScript.json")]
// public partial class HeartDialScriptExcel : ExcelResource
// {
//     public int ScriptID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public HeartDialEmoTypeEnum DefaultEmoType { get; set; } = HeartDialEmoTypeEnum.Peace;
//
//     [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
//     public List<HeartDialStepTypeEnum> StepList { get; set; } = [];
//
//     [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
//     public List<HeartDialEmoTypeEnum> MissingEmoList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ScriptID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.HeartDialScriptData[ScriptID] = this;
//     }
// }
