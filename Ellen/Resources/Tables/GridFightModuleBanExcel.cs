// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightModuleBanRole.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "BMOEDKKDKIG", Verified = true, UnavailableReason = "")]
public sealed class GridFightModuleBanExcel : ExcelTableBase<GridFightModuleBanRoleConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightModuleBanRole.json")]
// public partial class GridFightModuleBanRoleExcel : ExcelResource
// {
//     public uint RoleId { get; set; }
//     public uint ModuleId { get; set; }
//
//     public override int GetId() => (int)RoleId;
//     public override void Loaded() => GameData.GridFightModuleBanRoleData.Add(this);
// }
//
// [ResourceEntity("GridFightModuleBanPortal.json")]
// public partial class GridFightModuleBanPortalExcel : ExcelResource
// {
//     public uint BanPortalId { get; set; }
//     public uint ModuleId { get; set; }
//
//     public override int GetId() => (int)BanPortalId;
//     public override void Loaded() => GameData.GridFightModuleBanPortalData.Add(this);
// }
//
// [ResourceEntity("GridFightModuleBanAugment.json")]
// public partial class GridFightModuleBanAugmentExcel : ExcelResource
// {
//     public uint BanAugmentId { get; set; }
//     public uint ModuleId { get; set; }
//
//     public override int GetId() => (int)BanAugmentId;
//     public override void Loaded() => GameData.GridFightModuleBanAugmentData.Add(this);
// }
