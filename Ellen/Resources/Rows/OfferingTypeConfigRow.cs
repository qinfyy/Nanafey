// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class OfferingTypeConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint MaxLevel;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 6)] public bool IsAutoOffer;
    [HsrField(Order = 1)] public uint ItemID;
    [HsrField(Order = 5)] public uint ActivityModuleID;
    [HsrField(Order = 4)] public uint UnlockID;
    [HsrField(Order = 3)] public uint LongTailLimit;
    public override uint GetId() => unchecked((uint)(ID));
}
