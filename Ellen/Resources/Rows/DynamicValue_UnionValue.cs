// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public struct DynamicValue_UnionValue
{
    // 未恢复的二进制成员，不参与自动反序列化。
    public double doubleValue;
    // 未恢复的二进制成员，不参与自动反序列化。
    public long longValue;
    // 未恢复的二进制成员，不参与自动反序列化。
    public DynamicValue_DynamicValueType valueType;
}
