// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum RaidEnterType : int
{
    Default = 0,
    SkipUI = 1,
    Performance = 2,
}
