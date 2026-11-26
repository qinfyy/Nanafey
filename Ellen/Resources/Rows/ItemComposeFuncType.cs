// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ItemComposeFuncType : int
{
    Unknown = 0,
    Compose = 1,
    Replace = 2,
}
