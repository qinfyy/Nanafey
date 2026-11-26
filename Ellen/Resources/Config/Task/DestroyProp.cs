// 实验性 bytes 迁移：旧模型暂停使用，保留源码供后续重建。
// namespace Ellen.Resources.Config.Task;
//
// public partial class DestroyProp : TaskConfigInfo
// {
//     public DynamicFloat ID { get; set; } = new();
//     public DynamicFloat GroupID { get; set; } = new();
//     public List<GroupEntityInfo> DestroyList { get; set; } = [];
// }
//
// public partial class GroupEntityInfo
// {
//     public DynamicFloat GroupID { get; set; } = new();
//     public DynamicFloat GroupInstanceID { get; set; } = new();
// }
//
// public partial class DynamicFloat
// {
//     public bool IsDynamic { get; set; }
//     public FixedValueInfo<int> FixedValue { get; set; } = new();
//
//     public int GetValue()
//     {
//         return IsDynamic ? 0 : FixedValue.Value;
//     }
// }
