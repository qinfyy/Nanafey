// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/AdventurePlayer.bytes",
    "BakedConfig/ExcelOutputGameCore/AdventurePlayerLD.bytes",
    "BakedConfig/ExcelOutputGameCore/AdventurePlayerTest.bytes",
    "BakedConfig/ExcelOutputGameCore/ActivityAdventurePlayer.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.AdventurePlayerExcelTable", Verified = true, UnavailableReason = "")]
public sealed class AdventurePlayerExcel : ExcelTableBase<AdventurePlayerRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AdventurePlayer.json,ActivityAdventurePlayer.json,AdventurePlayerLD.json", true)]
// public partial class AdventurePlayerExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int AvatarID { get; set; }
//     public List<int> MazeSkillIdList { get; set; } = [];
//     public string PlayerJsonPath { get; set; } = "";
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.AdventurePlayerData[ID] = this;
//     }
// }
