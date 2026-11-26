// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightBinaryDiffAddRule.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "IPKAFNKGMBN", Verified = true, UnavailableReason = "")]
public sealed class GridFightBinaryDiffAddRuleExcel : ExcelTableBase<GridFightBinaryDiffAddRuleConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightBinaryDiffAddRule.json")]
// public partial class GridFightBinaryDiffAddRuleExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint Quality { get; set; }
//     public uint EnemyDifficultyAddValue { get; set; }
//
//     public override int GetId() => (int)((ID << 4) | Quality);
//
//     public override void Loaded()
//     {
//         GameData.GridFightBinaryDiffAddRuleData.TryAdd(ID, []);
//         GameData.GridFightBinaryDiffAddRuleData[ID][Quality] = this;
//     }
// }
