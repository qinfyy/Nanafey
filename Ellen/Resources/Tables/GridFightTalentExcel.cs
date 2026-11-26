// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightTalent.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "AAIJPNIDDJM", Verified = true, UnavailableReason = "")]
public sealed class GridFightTalentExcel : ExcelTableBase<GridFightTalentConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightTalent.json")]
// public partial class GridFightTalentExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint Cost { get; set; }
//     public List<uint> PreTalentIDList { get; set; } = [];
//     public List<GridFightRatioValue> EffectParamList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightTalentData.TryAdd(ID, this);
//     }
// }
