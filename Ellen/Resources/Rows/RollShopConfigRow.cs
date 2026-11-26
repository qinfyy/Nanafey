// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RollShopConfigRow : ExcelRowBase
{
    [HsrField(Order = 9)] public MDEOCLLALOD[] SpecialGroupList = [];
    [HsrField(Order = 5)] public uint T2GroupID;
    [HsrField(Order = 7)] public uint T4GroupID;
    [HsrField(Order = 4)] public uint T1GroupID;
    [HsrField(Order = 8)] public uint SecretGroupID;
    [HsrField(Order = 1)] public HsrTextId ShopName;
    [HsrField(Order = 3)] public uint CostItemNum;
    [HsrField(Order = 6)] public uint T3GroupID;
    [HsrField(Order = 0)] public uint RollShopID;
    [HsrField(Order = 10)] public RollShopType RollShopType;
    [HsrField(Order = 2)] public uint CostItemID;
    [HsrField(Order = 11)] public int IntroduceID;
    public override uint GetId() => unchecked((uint)(RollShopID));
}
