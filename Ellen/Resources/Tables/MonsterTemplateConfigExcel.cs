// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/MonsterTemplateConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/MonsterTemplateTestConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/MonsterTemplateUniqueConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MonsterTemplateExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MonsterTemplateConfigExcel : ExcelTableBase<MonsterTemplateRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// // 4.4 splits NPC monster templates out to MonsterTemplateUniqueConfig.json; merged
// // resource trees keep them in the main table, so first-loaded wins via TryAdd.
// [ResourceEntity("MonsterTemplateConfig.json,MonsterTemplateUniqueConfig.json", true)]
// public partial class MonsterTemplateConfigExcel : ExcelResource
// {
//     public int MonsterTemplateID { get; set; }
//     public List<int> NPCMonsterList { get; set; } = [];
//     public int MonsterCampID { get; set; }
//
//     public override int GetId()
//     {
//         return MonsterTemplateID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MonsterTemplateConfigData.TryAdd(MonsterTemplateID, this);
//     }
// }
