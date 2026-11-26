// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightRoleBasicInfo.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DINBKLGGOCJ", Verified = true, UnavailableReason = "")]
public sealed class GridFightRoleBasicInfoExcel : ExcelTableBase<GridFightRoleConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightRoleBasicInfo.json")]
// public partial class GridFightRoleBasicInfoExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint SpecialAvatarID { get; set; }
//     public uint AvatarID { get; set; }
//     public uint SeasonID { get; set; }
//     public uint Rarity { get; set; }
//     public string FrontBackType { get; set; } = "Front";
//     public uint EquipmentID { get; set; }
//     public List<uint> TraitList { get; set; } = [];
//     public List<string> RoleSavedValueList { get; set; } = [];
//     public bool IsInPool { get; set; }
//     public bool IsInBook { get; set; }
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightRoleBasicInfoData.TryAdd(ID, this);
//     }
// }
