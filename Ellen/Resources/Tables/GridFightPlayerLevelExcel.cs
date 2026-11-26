// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightPlayerLevel.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "PAKEEGONMOJ", Verified = true, UnavailableReason = "")]
public sealed class GridFightPlayerLevelExcel : ExcelTableBase<GridFightPlayerLevelConfigRow>;

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightPlayerLevel.json")]
// public partial class GridFightPlayerLevelExcel : ExcelResource
// {
//     public uint PlayerLevel { get; set; }
//     public uint LevelUpExp { get; set; }
//     public uint AvatarMaxNumber { get; set; }
//     public uint Rarity1Weight { get; set; }
//     public uint Rarity2Weight { get; set; }
//     public uint Rarity3Weight { get; set; }
//     public uint Rarity4Weight { get; set; }
//     public uint Rarity5Weight { get; set; }
//
//     [JsonIgnore] public List<uint> RarityWeights =>
//         [Rarity1Weight, Rarity2Weight, Rarity3Weight, Rarity4Weight, Rarity5Weight];
//
//     public override int GetId()
//     {
//         return (int)PlayerLevel;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightPlayerLevelData.TryAdd(PlayerLevel, this);
//     }
// }
