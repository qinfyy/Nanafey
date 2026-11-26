// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightAugment.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "GAOBINAMPJG", Verified = true, UnavailableReason = "")]
public sealed class GridFightAugmentExcel : ExcelTableBase<GridFightAugmentConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightAugment.json")]
// public partial class GridFightAugmentExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint CategoryID { get; set; }
//     public List<string> AugmentSavedValueList { get; set; } = [];
//     public List<uint> ChapterLimitList { get; set; } = [];
//     [JsonConverter(typeof(StringEnumConverter))] public GridFightAugmentQualityEnum Quality { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightAugmentData.TryAdd(ID, this);
//     }
// }
