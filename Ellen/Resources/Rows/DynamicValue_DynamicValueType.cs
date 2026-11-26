// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum DynamicValue_DynamicValueType : byte
{
    INT = 0,
    FLOAT = 1,
    BOOL = 2,
    ARRAY = 3,
    MAP = 4,
    STRING = 5,
    NULL = 6,
}
