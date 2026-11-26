// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ShopGoodsConfigRow : ExcelRowBase
{
    [HsrField(Order = 6)] public uint[] CurrencyList = [];
    [HsrField(Order = 7)] public uint[] CurrencyCostList = [];
    [HsrField(Order = 16)] public uint[] OnShelfValue2List = [];
    [HsrField(Order = 12)] public uint[] LimitValue2List = [];
    [HsrField(Order = 14)] public uint[] OnShelfValue1List = [];
    [HsrField(Order = 10)] public uint[] LimitValue1List = [];
    [HsrField(Order = 1)] public uint ItemID;
    [HsrField(Order = 9)] public LimitType LimitType1;
    [HsrField(Order = 26)] public uint TagParam;
    [HsrField(Order = 8)] public uint GoodsSortID;
    [HsrField(Order = 19)] public uint CycleDays;
    [HsrField(Order = 13)] public LimitType OnShelfType1;
    [HsrField(Order = 4)] public uint Level;
    [HsrField(Order = 20)] public int RefreshOffset;
    [HsrField(Order = 3)] public uint ItemCount;
    [HsrField(Order = 22)] public uint ShopID;
    [HsrField(Order = 5)] public uint Rank;
    [HsrField(Order = 11)] public LimitType LimitType2;
    [HsrField(Order = 28)] public bool IsNew;
    [HsrField(Order = 21)] public bool IsLimitedTimePurchase;
    [HsrField(Order = 24)] public bool IsOnSale;
    [HsrField(Order = 27)] public uint ActivityModuleID;
    [HsrField(Order = 25)] public ShopGoodTag TagType;
    [HsrField(Order = 2)] public uint ItemGroupID;
    [HsrField(Order = 15)] public LimitType OnShelfType2;
    [HsrField(Order = 0)] public uint GoodsID;
    [HsrField(Order = 17)] public uint LimitTimes;
    [HsrField(Order = 23)] public uint ScheduleDataID;
    [HsrField(Order = 18)] public GoodsRefreshType RefreshType;
    public override uint GetId() => unchecked((uint)(GoodsID));
}
