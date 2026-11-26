// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/AvatarSkillConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarSkillConfigLD.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarTestSkillConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarSkillConfigTrial.bytes",
    "BakedConfig/ExcelOutputGameCore/SpecialNPCSkillConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityAvatarSkillConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityAvatarSkillConfigLD.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightFrontSkill.bytes",
    "BakedConfig/ExcelOutputGameCore/CommonAvatarSkillConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/CommonAvatarSkillConfigLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.AvatarSkillExcelTable", Verified = true, UnavailableReason = "")]
public sealed class GridFightFrontSkillExcel : ExcelTableBase<AvatarSkillRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightFrontSkill.json")]
// public partial class GridFightFrontSkillExcel : ExcelResource
// {
//     public uint SkillID { get; set; }
//     public List<FixedValueInfo<double>> ParamList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)SkillID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightFrontSkillData.TryAdd(SkillID, this);
//     }
// }
