// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightShopPriceConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public uint SellGoldStar3;
    [HsrField(Order = 6)] public uint BuyGoldStar2;
    [HsrField(Order = 0)] public uint Rarity;
    [HsrField(Order = 7)] public uint BuyGoldStar3;
    [HsrField(Order = 1)] public uint SellGoldStar1;
    [HsrField(Order = 4)] public uint SellGoldStar4;
    [HsrField(Order = 5)] public uint BuyGoldStar1;
    [HsrField(Order = 2)] public uint SellGoldStar2;
    [HsrField(Order = 8)] public uint BuyGoldStar4;
    public override uint GetId() => unchecked((uint)((int)Rarity));
}
