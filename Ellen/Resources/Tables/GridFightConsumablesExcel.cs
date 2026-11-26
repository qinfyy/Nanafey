// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightConsumables.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "BFJIOLPDBDB", Verified = true, UnavailableReason = "")]
public sealed class GridFightConsumablesExcel : ExcelTableBase<GridFightConsumablesConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightConsumables.json")]
// public partial class GridFightConsumablesExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public bool IfStack { get; set; }
//     public bool IfConsume { get; set; }
//     public List<uint> ConsumableParamList { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightConsumeTypeEnum ConsumableRule { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightConsumablesData.TryAdd(ID, this);
//     }
// }
