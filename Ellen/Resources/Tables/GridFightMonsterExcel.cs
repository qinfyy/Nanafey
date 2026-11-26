// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightMonster.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "GDGKEIGEPFJ", Verified = true, UnavailableReason = "")]
public sealed class GridFightMonsterExcel : ExcelTableBase<GridFightMonsterConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightMonster.json")]
// public partial class GridFightMonsterExcel : ExcelResource
// {
//     public uint MonsterID { get; set; }
//     public uint Star3EliteGroup3 { get; set; }
//     public uint MonsterTier { get; set; }
//     public uint Star1EliteGroup3 { get; set; }
//     public uint Star4EliteGroup3 { get; set; }
//     public uint Star2EliteGroup3 { get; set; }
//
//     public override int GetId()
//     {
//         return (int)MonsterID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightMonsterData.TryAdd(MonsterID, this);
//     }
// }
