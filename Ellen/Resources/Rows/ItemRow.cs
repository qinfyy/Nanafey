// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ItemRow : ExcelRowBase
{
    [HsrField(Order = 13)] public string ItemAvatarIconPath = "";
    [HsrField(Order = 12)] public string ItemCurrencyIconPath = "";
    [HsrField(Order = 11)] public string ItemFigureIconPath = "";
    [HsrField(Order = 17)] public ItemConfig[] ReturnItemIDList = [];
    [HsrField(Order = 10)] public string ItemIconPath = "";
    [HsrField(Order = 16)] public uint[] CustomDataList = [];
    [HsrField(Order = 3)] public uint InventoryDisplayTag;
    [HsrField(Order = 20)] public ItemSellType SellType;
    [HsrField(Order = 5)] public uint PurposeType;
    [HsrField(Order = 9)] public HsrTextId ItemBGDesc;
    [HsrField(Order = 2)] public ItemSubType ItemSubType;
    [HsrField(Order = 14)] public uint PileLimit;
    [HsrField(Order = 19)] public uint ItemGroup;
    [HsrField(Order = 15)] public ItemUseMethod UseMethod;
    [HsrField(Order = 1)] public ItemMainType ItemMainType;
    [HsrField(Order = 4)] public ItemRarity Rarity;
    [HsrField(Order = 7)] public HsrTextId ItemName;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 6)] public bool isVisible;
    [HsrField(Order = 18)] public bool IsShowRedDot;
    [HsrField(Order = 8)] public HsrTextId ItemDesc;
    public override uint GetId() => unchecked((uint)(ID));
}
