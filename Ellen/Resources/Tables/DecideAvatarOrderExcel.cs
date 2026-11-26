// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/DecideAvatarOrder.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.DecideAvatarOrderExcelTable", Verified = true, UnavailableReason = "")]
public sealed class DecideAvatarOrderExcel : ExcelTableBase<DecideAvatarOrderRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("DecideAvatarOrder.json")]
// public partial class DecideAvatarOrderExcel : ExcelResource
// {
//     public int ItemID { get; set; } = 0;
//     public int Order { get; set; } = 0;
//
//     public override int GetId()
//     {
//         return ItemID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.DecideAvatarOrderData.Add(ItemID, this);
//     }
// }
