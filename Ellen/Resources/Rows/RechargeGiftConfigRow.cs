// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RechargeGiftConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint[] GiftIDList = [];
    [HsrField(Order = 3)] public string[] DiscountForFiat = [];
    [HsrField(Order = 0)] public uint GiftType;
    [HsrField(Order = 2)] public float Discount;
    [HsrField(Order = 4)] public bool IsRedDotHide;
    public override uint GetId() => unchecked((uint)(GiftType));
}
