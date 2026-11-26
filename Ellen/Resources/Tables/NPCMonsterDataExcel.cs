// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/NPCMonsterData.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.NPCMonsterDataExcelTable", Verified = true, UnavailableReason = "")]
public sealed class NPCMonsterDataExcel : ExcelTableBase<NPCMonsterDataRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Scene;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("NPCMonsterData.json")]
// public partial class NPCMonsterDataExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public HashName NPCName { get; set; } = new();
//     public string JsonPath { get; set; } = "";
//     public string ConfigEntityPath { get; set; } = "";
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public MonsterRankEnum Rank { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.NpcMonsterDataData.Add(ID, this);
//     }
// }
