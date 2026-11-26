// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightCyreneModify.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "PLLPJFKGDEH", Verified = true, UnavailableReason = "")]
public sealed class GridFightRoleSkillModifyExcel : ExcelTableBase<GridFightCyreneModifyConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightCyreneModify.json")]
// public partial class GridFightRoleSkillModifyExcel : ExcelResource
// {
//     public uint ModifyRoleID { get; set; }
//     public uint ModifySkillID { get; set; }
//
//     [JsonProperty("CyreneMultipleValueKey")]
//     public string MultipleValueKey { get; set; } = "";
//
//     public override int GetId()
//     {
//         return (int)ModifySkillID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightRoleSkillModifyData.Add(this);
//     }
// }
