// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ItemComposeConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public uint[] SpecialMaterialCost = [];
    [HsrField(Order = 2)] public uint[] RelicList = [];
    [HsrField(Order = 6)] public ItemConfig[] MaterialCost = [];
    [HsrField(Order = 14)] public uint[] ItemComposeTag = [];
    [HsrField(Order = 16)] public uint[] LimitTypeParam = [];
    [HsrField(Order = 15)] public ItemComposeLimitType LimitType;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 4)] public uint SpecialMaterialCostNumber;
    [HsrField(Order = 17)] public uint LimitValue;
    [HsrField(Order = 10)] public uint WorldLevelRequire;
    [HsrField(Order = 5)] public uint ItemID;
    [HsrField(Order = 18)] public ItemComposeFuncType FuncType;
    [HsrField(Order = 7)] public uint CoinCost;
    [HsrField(Order = 12)] public uint MaxCount;
    [HsrField(Order = 11)] public uint FormulaRequire;
    [HsrField(Order = 9)] public uint Order;
    [HsrField(Order = 8)] public uint Type;
    [HsrField(Order = 1)] public FormulaType FormulaType;
    [HsrField(Order = 13)] public bool IsShowHoldNumber;
    [HsrField(Order = 19)] public bool IsCanAcceleratedCompose;
    public override uint GetId() => unchecked((uint)(ID));
}
