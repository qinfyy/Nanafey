// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/MonsterConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/MonsterTestConfig.bytes",
    "BakedConfig/ExcelOutputGameCore/MonsterUniqueConfig.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.MonsterExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MonsterConfigExcel : ExcelTableBase<MonsterRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// // 4.4 splits NPC monsters out to MonsterUniqueConfig.json; merged resource trees
// // keep them in the main table, so first-loaded wins via TryAdd.
// [ResourceEntity("MonsterConfig.json,MonsterUniqueConfig.json", true)]
// public partial class MonsterConfigExcel : ExcelResource
// {
//     public int MonsterID { get; set; }
//     public int MonsterTemplateID { get; set; }
//     public int HardLevelGroup { get; set; }
//     public List<int> SummonIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return MonsterID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MonsterConfigData.TryAdd(MonsterID, this);
//     }
// }
