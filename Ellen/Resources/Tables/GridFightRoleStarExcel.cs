// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightRoleStar.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "PDDAIECIEJI", Verified = true, UnavailableReason = "")]
public sealed class GridFightRoleStarExcel : ExcelTableBase<GridFightRoleStarConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightRoleStar.json")]
// public partial class GridFightRoleStarExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint Star { get; set; }
//     public uint BEID { get; set; }
//     public List<uint> SkillOverrideSrc { get; set; } = [];
//     public List<uint> SkillOverrideDest { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightRoleStarData.TryAdd(ID << 4 | Star, this);
//     }
// }
