// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutputAdventureGame/MarbleSeal.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "DAGOILJAIOH", Verified = true, UnavailableReason = "")]
public sealed class MarbleSealExcel : ExcelTableBase<MarbleSealRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MarbleSeal.json")]
// public partial class MarbleSealExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int Attack { get; set; }
//     public float MaxSpeed { get; set; }
//     public float Mass { get; set; }
//     public int Hp { get; set; }
//     public int ActionPriority { get; set; }
//     public float Size { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MarbleSealData.Add(ID, this);
//     }
// }
