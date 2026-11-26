// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightConsumablesConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] ConsumableParamList = [];
    [HsrField(Order = 1)] public GridFightConsumeType ConsumableRule;
    [HsrField(Order = 5)] public HsrTextId ConsumableDesc;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public bool IfStack;
    [HsrField(Order = 4)] public bool IfConsume;
    public override uint GetId() => unchecked((uint)((int)ID));
}
