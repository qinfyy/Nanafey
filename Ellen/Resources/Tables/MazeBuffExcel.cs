// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/MazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarMazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarMazeBuffLD.bytes",
    "BakedConfig/ExcelOutputGameCore/AvatarTestMazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/EvolveBuildMazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/EvoBdSCMazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/RogueMagicMazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/RogueMazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/FateMazeBuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightTraitMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightAffixMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightAugmentMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightPortalMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightTalentMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightEquipMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightEhanceMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightProjMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightSpotLightMazebuff.bytes",
    "BakedConfig/ExcelOutputGameCore/GridFightTraitMazebuffS2.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.MazeBuffExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MazeBuffExcel : ExcelTableBase<MazeBuffRow>
{
    // 分片或复合键可共享 uint 查询 ID；重复时必须使用 GetRowsById。
    protected override bool AllowDuplicateIds => true;
}

// 以下为暂停使用的旧表。
// using Ellen.Proto;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MazeBuff.json,AvatarMazeBuff.json,AvatarMazeBuffLD.json", true)]
// public partial class MazeBuffExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int Lv { get; set; }
//     public string ModifierName { get; set; } = string.Empty;
//     public string MazeBuffType { get; set; } = string.Empty;
//     public string InBattleBindingType { get; set; } = string.Empty;
//     public string InBattleBindingKey { get; set; } = string.Empty;
//     public string UseType { get; set; } = string.Empty;
//
//     public override int GetId()
//     {
//         return ID * 10 + Lv;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MazeBuffData.TryAdd(GetId(), this);
//     }
//
//     public BattleBuff ToProto()
//     {
//         return new BattleBuff
//         {
//             Id = (uint)ID,
//             Level = (uint)Lv
//         };
//     }
// }
