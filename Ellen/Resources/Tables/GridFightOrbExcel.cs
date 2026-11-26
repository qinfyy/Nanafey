// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightOrb.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "BDCGALOPFMD", Verified = true, UnavailableReason = "")]
public sealed class GridFightOrbExcel : ExcelTableBase<GridFightOrbConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightOrb.json")]
// public partial class GridFightOrbExcel : ExcelResource
// {
//     public uint BonusID { get; set; }
//     public uint OrbID { get; set; }
//     public HashName OrbName { get; set; } = new();
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightOrbTypeEnum Type { get; set; }
//
//     public override int GetId()
//     {
//         return (int)OrbID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightOrbData.TryAdd(OrbID, this);
//     }
// }
