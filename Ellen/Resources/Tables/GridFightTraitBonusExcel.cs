// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightTraitBonus.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DFHAIKNEKAI", Verified = true, UnavailableReason = "")]
public sealed class GridFightTraitBonusExcel : ExcelTableBase<GridFightTraitBonusConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightTraitBonus.json")]
// public partial class GridFightTraitBonusExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint BonusThreshold { get; set; }
//     public List<uint> BonusParamList { get; set; } = [];
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightTraitBonusTypeEnum BonusType { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightTraitBonusData.TryAdd(ID, []);
//         GameData.GridFightTraitBonusData[ID].TryAdd(BonusThreshold, this);
//     }
// }
