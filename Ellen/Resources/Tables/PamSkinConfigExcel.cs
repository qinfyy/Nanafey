// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/PamSkinConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "LHBJFFHJAFM", Verified = true, UnavailableReason = "")]
public sealed class PamSkinConfigExcel : ExcelTableBase<PamSkinConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("PamSkinConfig.json")]
// public partial class PamSkinConfigExcel : ExcelResource
// {
//     public int SkinID { get; set; }
//
//     public override int GetId()
//     {
//         return SkinID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.PamSkinConfigData.Add(SkinID, this);
//     }
// }
