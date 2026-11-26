// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputGameCore/GridFightItems.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DBDCFJJLNFC", Verified = true, UnavailableReason = "")]
public sealed class GridFightItemsExcel : ExcelTableBase<GridFightItemConfigRow>;

// 以下为暂停使用的旧表。
// using System.Collections.Generic;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightItems.json")]
// public partial class GridFightItemsExcel : ExcelResource
// {
//     public uint ID { get; set; }
//     public HashName ItemName { get; set; } = new();
//
//     public override int GetId()
//     {
//         return (int)ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightItemsData.TryAdd(ID, this);
//     }
// }
