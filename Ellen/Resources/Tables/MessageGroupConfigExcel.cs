// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MessageGroupConfig.bytes",
    "BakedConfig/ExcelOutput/MessageGroupConfigLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "RPG.GameCore.MessageGroupExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MessageGroupConfigExcel : ExcelTableBase<MessageGroupRow>;

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MessageGroupConfig.json")]
// public partial class MessageGroupConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public int MessageContactsID { get; set; }
//     public List<int> MessageSectionIDList { get; set; } = [];
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MessageGroupConfigData.Add(ID, this);
//     }
//
//     public override void AfterAllDone()
//     {
//         GameData.MessageContactsConfigData[MessageContactsID].Groups.Add(this);
//         MessageSectionIDList.ForEach(m =>
//         {
//             GameData.MessageSectionConfigData.TryGetValue(m, out var section);
//             if (section != null) section.GroupID = ID;
//         });
//     }
// }
