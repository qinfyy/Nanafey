// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengePeakBossConfigRow : ExcelRowBase
{
    [HsrField(Order = 5)] public uint[] HardEventIDList = [];
    [HsrField(Order = 6)] public uint[] HardTagList = [];
    [HsrField(Order = 2)] public uint[] BuffList = [];
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public HsrTextId HardTitle;
    [HsrField(Order = 4)] public uint HardTarget;
    [HsrField(Order = 3)] public uint ColorMedalTarget;
    public override uint GetId() => unchecked((uint)(ID));
}
