// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/UpgradeAvatarEquipment.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "OIIDDEDEBBK", Verified = true, UnavailableReason = "")]
public sealed class UpgradeAvatarEquipmentExcel : ExcelTableBase<MGDPMNHPBOC>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("UpgradeAvatarEquipment.json")]
// public partial class UpgradeAvatarEquipmentExcel : ExcelResource
// {
//     [JsonProperty("ELADHEIOONA")] public uint EquipmentId { get; set; }
//
//     [JsonProperty("FJIFJPGEJID")]
//     [JsonConverter(typeof(StringEnumConverter))]
//     public AvatarBaseTypeEnum BaseType { get; set; }
//
//     public override int GetId()
//     {
//         return (int)BaseType;
//     }
//
//     public override void Loaded()
//     {
//         GameData.UpgradeAvatarEquipmentData.TryAdd(BaseType, this);
//     }
// }
