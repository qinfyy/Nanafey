// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum HeartDialStepType : int
{
    Missing = 0,
    Full = 1,
    Lock = 2,
    UnLock = 3,
    Normal = 4,
    Control = 5,
}
