// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/AvatarExpItemConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.AvatarExpItemConfigExcelTable", Verified = true, UnavailableReason = "")]
public sealed class AvatarExpItemConfigExcel : ExcelTableBase<AvatarExpItemConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("AvatarExpItemConfig.json")]
// public partial class AvatarExpItemConfigExcel : ExcelResource
// {
//     public int ItemID { get; set; }
//     public int Exp { get; set; }
//
//     public override int GetId()
//     {
//         return ItemID;
//     }
//
//     public override void Loaded()
//     {
//         if (Exp > 0) GameData.AvatarExpItemConfigData.Add(GetId(), this);
//     }
//
//     public override void AfterAllDone()
//     {
//         GameData.ItemConfigData.TryGetValue(ItemID, out var itemConfig);
//         if (itemConfig == null) return;
//         itemConfig.Exp = Exp;
//     }
// }
