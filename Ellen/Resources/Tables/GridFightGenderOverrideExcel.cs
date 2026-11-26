// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
// 未在 4.7.51 Dump 中找到明确对应的原生表

// 以下为暂停使用的旧表。
//
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("GridFightGenderOverride.json")]
// public partial class GridFightGenderOverrideExcel : ExcelResource
// {
//     public uint RoleID { get; set; }
//     public uint AvatarID { get; set; }
//     public uint Star { get; set; }
//     public string JsonOverridePath { get; set; } = string.Empty;
//
//     public override int GetId()
//     {
//         return (int)((RoleID << 4) | Star);
//     }
//
//     public override void Loaded()
//     {
//         GameData.GridFightGenderOverrideData.TryAdd((RoleID << 4) | Star, this);
//     }
// }
