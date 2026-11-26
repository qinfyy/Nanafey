// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/GridFightSeasonTalent.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "KADMGFEBFOD", Verified = true, UnavailableReason = "")]
public sealed class GridFightSeasonTalentExcel : ExcelTableBase<GridFightSeasonTalentConfigRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightSeasonTalent.json")]
// public partial class GridFightSeasonTalentExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public uint Cost { get; set; }
//     public uint SeasonID { get; set; }
//     public List<uint> PreTalentIDList { get; set; } = [];
//     public List<GridFightRatioValue> EffectParamList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//     public override void Loaded()
//     {
//         GameData.GridFightSeasonTalentData.TryAdd(ID, this);
//     }
// }
