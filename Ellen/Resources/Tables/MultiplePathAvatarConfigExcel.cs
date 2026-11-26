// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
using AnimeSDK.HSR.DesignData;
using Ellen.Resources.Rows;

namespace Ellen.Resources.Tables;

[HsrTable(Path = new[]
{
    "BakedConfig/ExcelOutput/MultiplePathAvatarConfig.bytes",
}, HasHashIndex = true)]
[BinaryTable(NativeType = "JNJIHIFAFLA", Verified = true, UnavailableReason = "")]
public sealed class MultiplePathAvatarConfigExcel : ExcelTableBase<MultiplePathAvatarConfigRow>;

// 以下为暂停使用的旧表。
// using Ellen.Enums.Avatar;
// using Ellen.Enums.Quest;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Converters;
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("MultiplePathAvatarConfig.json")]
// public partial class MultiplePathAvatarConfigExcel : ExcelResource
// {
//     public List<Condition> UnlockConditions { get; set; } = [];
//     public string ChangeConfigPath { get; set; } = "";
//
//     [JsonConverter(typeof(StringEnumConverter))]
//     public GenderTypeEnum Gender { get; set; }
//
//     public int AvatarID { get; set; }
//     public int BaseAvatarID { get; set; }
//
//     public override int GetId()
//     {
//         return AvatarID;
//     }
//
//     public override void Loaded()
//     {
//         GameData.MultiplePathAvatarConfigData.Add(AvatarID, this);
//     }
// }
//
// public partial class Condition
// {
//     public string Param { get; set; } = "";
//     public ConditionTypeEnum Type { get; set; }
// }
