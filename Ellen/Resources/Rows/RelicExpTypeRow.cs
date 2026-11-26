// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RelicExpTypeRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint Exp;
    [HsrField(Order = 1)] public uint Level;
    [HsrField(Order = 0)] public uint TypeID;
    public override uint GetId() => unchecked((uint)(TypeID * 100 + Level));
}
