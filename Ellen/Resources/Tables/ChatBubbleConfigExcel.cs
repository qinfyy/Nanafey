// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/ChatBubbleConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "JHJPKHLOOHB", Verified = true, UnavailableReason = "")]
public sealed class ChatBubbleConfigExcel : ExcelTableBase<ChatBubbleRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("ChatBubbleConfig.json")]
// public partial class ChatBubbleConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.ChatBubbleConfigData[ID] = this;
//     }
// }
