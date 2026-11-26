// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightTraitEffect.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DFALBMJNBBB", Verified = true, UnavailableReason = "")]
public sealed class GridFightTraitEffectExcel : ExcelTableBase<GridFightTraitEffectIdConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightTraitEffect.json")]
// public partial class GridFightTraitEffectExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightTraitEffectTypeEnum TraitEffectType { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightTraitEffectData.TryAdd(ID, this);
//     }
// }
