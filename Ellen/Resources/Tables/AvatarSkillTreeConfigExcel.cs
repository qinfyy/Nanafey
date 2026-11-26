// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/AvatarSkillTreeConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarSkillTreeConfigLD.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarTestSkillTreeConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarSkillTreeConfigTrial.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.AvatarSkillTreeExcelTable", Verified = true, UnavailableReason = "")]
public sealed class AvatarSkillTreeConfigExcel : ExcelTableBase<AvatarSkillTreeRow>;

// 以下为暂停使用的旧表。
// using Ellen.Resources.Config;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AvatarSkillTreeConfig.json,AvatarSkillTreeConfigLD.json", true)]
// public partial class AvatarSkillTreeConfigExcel : ExcelResource
// {
//     public int PointID { get; set; }
//     public int Level { get; set; }
//     public int AvatarID { get; set; }
//     public string AnchorType { get; set; } = "";
//     public int EnhancedID { get; set; }
//     public bool DefaultUnlock { get; set; }
//     public int MaxLevel { get; set; }
//     public List<FixedValueInfo<double>> ParamList { get; set; } = [];
//
//     public int GetMultiPointId()
//     {
//         if (string.IsNullOrWhiteSpace(AnchorType)) return 0;
//
//         var result = 0;
//         var factor = 1;
//         for (var i = AnchorType.Length - 1; i >= 0; i--)
//         {
//             var ch = AnchorType[i];
//             if (ch is < '0' or > '9') break;
//             result += (ch - '0') * factor;
//             factor *= 10;
//         }
//
//         return result;
//     }
//
//     public override int GetId()
//     {
//         return PointID * 100 + Level;
//     }
//
//     public override void AfterAllDone()
//     {
//         GameData.AvatarConfigData.TryGetValue(AvatarID, out var excel);
//         GameData.AvatarSkillTreeConfigData.TryAdd(GetId(), this);
//         if (excel == null) return;
//
//         excel.DefaultSkillTree.TryAdd(EnhancedID, []);
//         excel.SkillTree.TryAdd(EnhancedID, []);
//         if (DefaultUnlock && excel.DefaultSkillTree[EnhancedID].All(x => x.PointID != PointID))
//             excel.DefaultSkillTree[EnhancedID].Add(this);
//         if (excel.SkillTree[EnhancedID].All(x => x.PointID != PointID)) excel.SkillTree[EnhancedID].Add(this);
//     }
// }
