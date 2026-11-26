// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/RollShopConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "FMCDDNCPOKH", Verified = true, UnavailableReason = "")]
public sealed class RollShopConfigExcel : ExcelTableBase<RollShopConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("RollShopConfig.json")]
// public partial class RollShopConfigExcel : ExcelResource
// {
//     public int RollShopID { get; set; }
//     public List<SpecialGroup> SpecialGroupList { get; set; } = [];
//     public uint CostItemID { get; set; }
//     public uint CostItemNum { get; set; }
//     public uint T1GroupID { get; set; }
//     public uint T2GroupID { get; set; }
//     public uint T3GroupID { get; set; }
//     public uint T4GroupID { get; set; }
//     public uint SecretGroupID { get; set; }
//     public string RollShopType { get; set; } = "";
//     public uint IntroduceID { get; set; }
//     public HashName ShopName { get; set; } = new();
//
//     public override int GetId()
//     {
//         return RollShopID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.RollShopConfigData.Add(GetId(), this);
//     }
// }
//
// public partial class SpecialGroup
// {
//     public string GroupID { get; set; } = "";
//     public int GroupValue { get; set; }
// }
