// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RechargeConfigRow : ExcelRowBase
{
    [HsrField(Order = 0)] public string ProductID = "";
    [HsrField(Order = 7)] public string GiftImage = "";
    [HsrField(Order = 1)] public string TierID = "";
    [HsrField(Order = 3)] public uint FirstCharge;
    [HsrField(Order = 2)] public uint GiftType;
    [HsrField(Order = 9)] public HsrTextId NormalRechargeConfirm;
    [HsrField(Order = 6)] public HsrTextId GiftName;
    [HsrField(Order = 5)] public uint ListOrder;
    [HsrField(Order = 4)] public uint NormalCharge;
    [HsrField(Order = 8)] public HsrTextId FirstRechangeConfirm;
    public override uint GetId() => unchecked((uint)GiftType);
}
