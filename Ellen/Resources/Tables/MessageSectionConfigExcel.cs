// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MessageSectionConfig.bytes",
    "BakedConfig/ExcelOutput/MessageSectionConfigLD.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "JJFGMBEKLPB", Verified = true, UnavailableReason = "")]
public sealed class MessageSectionConfigExcel : ExcelTableBase<MessageSectionRow>;

// 以下为暂停使用的旧表。
// using Newtonsoft.Json;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MessageSectionConfig.json")]
// public partial class MessageSectionConfigExcel : ExcelResource
// {
//     public int ID { get; set; }
//     public List<int> StartMessageItemIDList { get; set; } = [];
//     public bool IsPerformMessage { get; set; }
//     public int MainMissionLink { get; set; }
//
//     [JsonIgnore] public List<MessageItemConfigExcel> Items { get; set; } = [];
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
//         GameData.MessageSectionConfigData.Add(ID, this);
//     }
// }
