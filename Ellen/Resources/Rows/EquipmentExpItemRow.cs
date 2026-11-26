// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class EquipmentExpItemRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint ExpProvide;
    [HsrField(Order = 2)] public uint CoinCost;
    [HsrField(Order = 0)] public uint ItemID;
    public override uint GetId() => unchecked((uint)(ItemID));
}
