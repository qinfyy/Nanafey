// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightItemConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public string SmallIconPath = "";
    [HsrField(Order = 2)] public string IconPath = "";
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public int ItemPriority;
    [HsrField(Order = 4)] public HsrTextId ItemName;
    public override uint GetId() => unchecked((uint)((int)ID));
}
