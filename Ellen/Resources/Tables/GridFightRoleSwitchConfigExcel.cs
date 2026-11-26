// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightRoleSwitchConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "IGIIIDBBGLG", Verified = true, UnavailableReason = "")]
public sealed class GridFightRoleSwitchConfigExcel : ExcelTableBase<GridFightRoleSwitchConfigRow>;

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightRoleSwitchConfig.json")]
// public partial class GridFightRoleSwitchConfigExcel : ExcelResource
// {
//     public uint RoleID { get; set; }
//     public string Condition { get; set; } = string.Empty;
//     public List<uint> ParamList { get; set; } = [];
//     public uint BaseRoleID { get; set; }
//
//     public override int GetId()
//     {
//         return checked((int)RoleID);
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightRoleSwitchConfigData[RoleID] = this;
//     }
// }
