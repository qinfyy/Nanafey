// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class InteractRow : ExcelRowBase
{
    [HsrField(Order = 4)] public ItemConfig[] ItemCostList = [];
    [HsrField(Order = 5)] public bool IsEvent;
    [HsrField(Order = 0)] public uint InteractID;
    [HsrField(Order = 3)] public InteractCostType InteractCostType;
    [HsrField(Order = 2)] public PropState TargetState;
    [HsrField(Order = 1)] public PropState SrcState;
    [HsrField(Order = 6)] public HsrTextId InteractDesc;
    public override uint GetId() => unchecked((uint)(InteractID));
}
