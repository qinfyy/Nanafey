// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MessageContactsConfig.bytes",
    "BakedConfig/ExcelOutput/MessageContactsConfigLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MessageContactExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MessageContactsConfigExcel : ExcelTableBase<MessageContactRow>;

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MessageContactsConfig.json")]
// public partial class MessageContactsConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//
//     [JsonIgnore] public List<MessageGroupConfigExcel> Groups { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MessageContactsConfigData.Add(ID, this);
//     }
// }
