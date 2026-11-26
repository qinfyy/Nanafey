// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/UpgradeAvatarSubType.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "LEBDEICAGEP", Verified = true, UnavailableReason = "")]
public sealed class UpgradeAvatarSubTypeExcel : ExcelTableBase<GCNENGFLDHJ>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("UpgradeAvatarSubType.json")]
// public partial class UpgradeAvatarSubTypeExcel : ExcelResource
// {
//     [JsonProperty("DJPCAIKIONP")]
//     public uint AvatarId { get; set; }
//
//     [JsonProperty("COACLFEBBDA")]
//     [JsonConverter(typeof(StringEnumConverter))]
//     public UpgradeAvatarSubRelicTypeEnum SubType { get; set; }
//
//     public override int GetId()
//     {
//         if (AvatarId == 0)
//         {
//             throw new KeyNotFoundException("Upgrade Avatar Should Be Updated!");
//         }
//
//         return (int)AvatarId;
//     }
//
//     public override void Loaded()
//     {
//         GameData.UpgradeAvatarSubTypeData.TryAdd(AvatarId, this);
//     }
// }
