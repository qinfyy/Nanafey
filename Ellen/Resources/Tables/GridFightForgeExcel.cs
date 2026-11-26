// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightForge.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DPKNEEFDAKO", Verified = true, UnavailableReason = "")]
public sealed class GridFightForgeExcel : ExcelTableBase<GridFightForgeConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightForge.json")]
// public partial class GridFightForgeExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint EquipNum { get; set; }
//     public List<uint> ParamList { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightForgeFuncTypeEnum FuncType { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightForgeData.TryAdd(ID, this);
//     }
// }
