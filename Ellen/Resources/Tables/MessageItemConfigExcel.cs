// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MessageItemConfig.bytes",
    "BakedConfig/ExcelOutput/MessageItemConfigLD.bytes",
}, HasHashIndex = false)]
[BinaryTable(NativeType = "RPG.GameCore.MessageItemExcelTable", Verified = true, UnavailableReason = "")]
public sealed class MessageItemConfigExcel : ExcelTableBase<MessageItemRow>;

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MessageItemConfig.json")]
// public partial class MessageItemConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public List<int> NextItemIDList { get; set; } = [];
//     public int SectionID { get; set; }
//
//     [JsonIgnore] public int GroupID { get; set; }
//
//     public override int GetId()
//     {
//         return ID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MessageItemConfigData.Add(ID, this);
//     }
//
//     public override void AfterAllDone()
//     {
//         if (GameData.MessageSectionConfigData.TryGetValue(SectionID, out var value))
//         {
//             value.Items.Add(this);
//             GroupID = value.GroupID;
//         }
//     }
// }
