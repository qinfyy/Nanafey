// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class DailyActiveConfigRow : ExcelRowBase
{
    [HsrField(Order = 0)] public uint WorldLevel;
    [HsrField(Order = 1)] public uint Level;
    [HsrField(Order = 2)] public uint DailyActivePoint;
    [HsrField(Order = 3)] public uint DailyActiveReward;
    public override uint GetId() => unchecked((uint)(WorldLevel * 100 + Level));
}
