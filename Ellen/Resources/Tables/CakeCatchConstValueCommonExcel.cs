// 实验性迁移：旧 JSON 表模型保留为注释，使用完整 Row 和 SDK 表容器。
// 未在 4.7.51 Dump 中找到明确对应的原生表

// 以下为暂停使用的旧表。
// namespace Ellen.Resources.Tables;
//
// [ResourceEntity("CakeCatchConstValueCommon.json")]
// public partial class CakeCatchConstValueCommonExcel : ExcelResource
// {
//     public string ConstValueName { get; set; } = "";
//     public CakeCatchConstValue Value { get; set; } = new();
//
//     public override int GetId()
//     {
//         return ConstValueName?.GetHashCode() ?? 0;
//     }
//
//     public override void Loaded()
//     {
//         if (!string.IsNullOrEmpty(ConstValueName))
//             GameData.CakeCatchConstValueData[ConstValueName] = this;
//     }
// }
//
// public partial class CakeCatchConstValue
// {
//     public int? IntValue { get; set; }
//     public double? DoubleValue { get; set; }
//     public List<CakeCatchConstValue>? ArrayValue { get; set; }
// }
