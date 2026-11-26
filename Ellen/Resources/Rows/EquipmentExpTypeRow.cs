// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class EquipmentExpTypeRow : ExcelRowBase
{
    [HsrField(Order = 0)] public uint ExpType;
    [HsrField(Order = 1)] public uint Level;
    [HsrField(Order = 2)] public uint Exp;
    public override uint GetId() => unchecked((uint)(ExpType * 100 + Level));
}
