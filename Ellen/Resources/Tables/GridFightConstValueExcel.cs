// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/ConstValueCommon.bytes",
    "BakedConfig/ExcelOutputGameCore/ConstValueCommonTest.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityConstantPunkLord.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityExpeditionConst.bytes",
    "BakedConfig/ExcelOutputGameCore/ConstValueFantasticCommon.bytes",
    "BakedConfig/ExcelOutputGameCore/BattlePassConstValue.bytes",
    "BakedConfig/ExcelOutputGameCore/EvolveBuildConstValueCommon.bytes",
    "BakedConfig/ExcelOutputGameCore/EvoBdSCConstValueCommon.bytes",
    "BakedConfig/ExcelOutputGameCore/FightFestConstValueCommon.bytes",
    "BakedConfig/ExcelOutputGameCore/ElationBattleConstCommon.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightConstValueCommonV2.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightConstCommon.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightTraitConstValueS2.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.ConstValueCommonExcelTable", Verified = false, UnavailableReason = "RPG.GameCore.DynamicValue：原生字段顺序未完整恢复：arrayValue, mapValue, stringValue")]
public sealed class GridFightConstValueExcel : ExcelTableBase<ConstValueCommonRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// public partial class GridFightDynamicValue
// {
//     public long? IntValue { get; set; }
//     public double? DoubleValue { get; set; }
//     public bool? BoolValue { get; set; }
//     public string? StringValue { get; set; }
//     public List<GridFightDynamicValue>? ArrayValue { get; set; }
//     public Dictionary<string, GridFightDynamicValue>? MapValue { get; set; }
//
//     public uint AsUInt32(uint fallback = 0)
//     {
//         return IntValue is >= 0 and <= uint.MaxValue ? (uint)IntValue.Value : fallback;
//     }
//
//     public IReadOnlyList<uint> AsUInt32List()
//     {
//         return ArrayValue?.Select(value => value.AsUInt32()).ToList() ?? [];
//     }
// }
//
// [ResourceEntity("GridFightConstCommon.json,GridFightConstValueCommonV2.json", true)]
// public partial class GridFightConstValueExcel : ExcelResource
// {
//     public string ConstValueName { get; set; } = string.Empty;
//     public GridFightDynamicValue Value { get; set; } = new();
//
//     public override int GetId()
//     {
//         return StringComparer.Ordinal.GetHashCode(ConstValueName);
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightConstValueData[ConstValueName] = Value;
//     }
// }
