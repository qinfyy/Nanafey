// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightOrbConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public GridFightOrbType Type;
    [HsrField(Order = 1)] public uint BonusID;
    [HsrField(Order = 0)] public uint OrbID;
    [HsrField(Order = 2)] public HsrTextId OrbName;
    public override uint GetId() => unchecked((uint)((int)OrbID));
}
