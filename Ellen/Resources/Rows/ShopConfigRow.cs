// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ShopConfigRow : ExcelRowBase
{
    [HsrField(Order = 6)] public string ShopIconPath = "";
    [HsrField(Order = 12)] public uint[] LimitValue2List = [];
    [HsrField(Order = 10)] public uint[] LimitValue1List = [];
    [HsrField(Order = 7)] public string ShopBar = "";
    [HsrField(Order = 0)] public uint ShopID;
    [HsrField(Order = 2)] public ShopMainType ShopMainType;
    [HsrField(Order = 1)] public uint ShopGroupID;
    [HsrField(Order = 11)] public LimitType LimitType2;
    [HsrField(Order = 8)] public uint ShopSortID;
    [HsrField(Order = 15)] public uint ScheduleDataID;
    [HsrField(Order = 5)] public HsrTextId ShopDesc;
    [HsrField(Order = 4)] public HsrTextId ShopName;
    [HsrField(Order = 3)] public uint ShopType;
    [HsrField(Order = 9)] public LimitType LimitType1;
    [HsrField(Order = 16)] public uint ActivityModuleID;
    [HsrField(Order = 17)] public bool HideRemainTime;
    [HsrField(Order = 14)] public bool ServerVerification;
    [HsrField(Order = 13)] public bool IsOpen;
    public override uint GetId() => unchecked((uint)(ShopID));
}
