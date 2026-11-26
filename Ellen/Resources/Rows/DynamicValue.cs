// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class DynamicValue
{
    // 未恢复的二进制成员，不参与自动反序列化。
    public DynamicValue[] arrayValue = [];
    // 未恢复的二进制成员，不参与自动反序列化。
    public Dictionary<DynamicValue, DynamicValue> mapValue = [];
    // 未恢复的二进制成员，不参与自动反序列化。
    public string stringValue = "";
    [HsrField(Order = 0)] public DynamicValue_UnionValue unionValue;
}
