// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MazeChest.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "GGOAPBMJAFF", Verified = true, UnavailableReason = "")]
public sealed class MazeChestExcel : ExcelTableBase<MazeChestRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Scene;
// using Ellen.Util;
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MazeChest.json")]
// public partial class MazeChestExcel : ExcelResource
// {
//     public int WorldID { get; set; }
//     public int ID { get; set; }
//
//     [JsonConverter(typeof(SafeEnumListConverter<ChestTypeEnum>))]
//     public List<ChestTypeEnum> ChestType { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MazeChestData.Add(ID, this);
//     }
// }
