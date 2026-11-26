// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class PropStateIcon
{
    // 以下仅为原生运行时派生状态，不属于 bytes：AnchorKey, TimeRewindState, ColorInited, Category, ColorResult。
    [HsrField(Order = 2)] public string Color = "";
    [HsrField(Order = 0)] public PropState State;
    [HsrField(Order = 1)] public uint IconID;
}
