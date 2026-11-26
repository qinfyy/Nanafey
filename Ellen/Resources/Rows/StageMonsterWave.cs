// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class StageMonsterWave
{
    // 以下仅为原生运行时派生状态，不属于 bytes：_waveCache。
    [HsrField(Order = 4)] public uint Monster4;
    [HsrField(Order = 3)] public uint Monster3;
    [HsrField(Order = 1)] public uint Monster1;
    [HsrField(Order = 2)] public uint Monster2;
    [HsrField(Order = 0)] public uint Monster0;
}
