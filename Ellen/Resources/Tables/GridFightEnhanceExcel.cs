// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightEnhance.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AGHPHMBCLNA", Verified = true, UnavailableReason = "")]
public sealed class GridFightEnhanceExcel : ExcelTableBase<GridFightEnhanceConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.GridFight;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightEnhance.json")]
// public partial class GridFightEnhanceExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint GroupID { get; set; }
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GridFightEnhanceConditionEnum SelectCondition { get; set; }
//
//     public List<GridFightRatioValue> EffectParamList { get; set; } = [];
//
//     /// <summary>选项产出的装备 ID，升费选项则是目标角色 ID。</summary>
//     public uint FirstEffectParam => (uint)Math.Max(0, EffectParamList.FirstOrDefault()?.Value ?? 0);
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightEnhanceData.TryAdd(ID, this);
//     }
// }
