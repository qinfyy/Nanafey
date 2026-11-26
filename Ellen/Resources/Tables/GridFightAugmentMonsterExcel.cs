// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightAugmentMonster.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "PHKHDCADMJF", Verified = true, UnavailableReason = "")]
public sealed class GridFightAugmentMonsterExcel : ExcelTableBase<GridFightAugmentMonsterConfigRow>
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
// [ResourceEntity("GridFightAugmentMonster.json")]
// public partial class GridFightAugmentMonsterExcel : ExcelResource
// {
//     public uint DivisionLevel { get; set; }
//     public uint EnemyDiffLvAdd { get; set; }
//     [JsonConverter(typeof(StringEnumConverter))] public GridFightAugmentQualityEnum Quality { get; set; }
//
//     public override int GetId()
//     {
//         return (int)DivisionLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightAugmentMonsterData.TryAdd(DivisionLevel, []);
//         GameData.GridFightAugmentMonsterData[DivisionLevel][Quality] = this;
//     }
// }
