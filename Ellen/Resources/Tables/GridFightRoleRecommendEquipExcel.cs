// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightRoleRecommendEquip.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "FLLNBBCELHP", Verified = true, UnavailableReason = "")]
public sealed class GridFightRoleRecommendEquipExcel : ExcelTableBase<GridFightRoleRecommendEquipConfigRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightRoleRecommendEquip.json")]
// public partial class GridFightRoleRecommendEquipExcel : ExcelResource
// {
//     public uint RoleID { get; set; }
//     public string FrontBackType { get; set; } = "Front";
//     public List<uint> FirstRecommendEquipList { get; set; } = [];
//     public List<uint> SecondRecommendEquipList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)RoleID;
//     }
//
//     public override void Loaded()
//     {
//         if (!GameData.GridFightRoleRecommendEquipData.TryGetValue(RoleID, out var rows))
//             GameData.GridFightRoleRecommendEquipData[RoleID] = rows = [];
//         rows.Add(this);
//     }
// }
