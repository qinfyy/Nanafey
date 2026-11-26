// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightBasicBonusPoolV2.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "NIKPFLFOKBF", Verified = true, UnavailableReason = "")]
public sealed class GridFightBasicBonusPoolV2Excel : ExcelTableBase<GridFightBasicBonusConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightBasicBonusPoolV2.json")]
// public partial class GridFightBasicBonusPoolV2Excel : ExcelResource
// {
//     public uint BonusID { get; set; }
//     public uint Value { get; set; }
//     public uint BonusTypeParam { get; set; }
//     public List<uint> BonusTypeParamList { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightBonusTypeEnum BonusType { get; set; }
//
//     public override int GetId()
//     {
//         return (int)BonusID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightBasicBonusPoolV2Data.TryAdd(BonusID, this);
//     }
// }
