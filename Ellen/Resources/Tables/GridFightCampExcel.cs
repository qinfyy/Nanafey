// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightCamp.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AOCIBNFPHDL", Verified = true, UnavailableReason = "")]
public sealed class GridFightCampExcel : ExcelTableBase<GridFightCampConfigRow>;

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightCamp.json")]
// public partial class GridFightCampExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint SeasonID { get; set; }
//     public uint BossBattleArea { get; set; }
//     public uint IfRandomEnabled { get; set; }
//     public uint InitialRandomCode { get; set; }
//     public List<uint> BattleAreaList { get; set; } = [];
//     public List<uint> MonsterList { get; set; } = [];
//
//     [JsonIgnore] public List<GridFightMonsterExcel> Monsters { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightCampData.TryAdd(ID, this);
//     }
//
//     public override void AfterAllDone()
//     {
//         foreach (var monsterId in MonsterList)
//         {
//             if (GameData.GridFightMonsterData.TryGetValue(monsterId, out var monster))
//             {
//                 Monsters.Add(monster);
//             }
//         }
//     }
// }
