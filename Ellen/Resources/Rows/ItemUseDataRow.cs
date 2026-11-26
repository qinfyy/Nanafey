// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ItemUseDataRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint[] UseParam = [];
    [HsrField(Order = 0)] public uint UseDataID;
    [HsrField(Order = 3)] public bool IsAutoUse;
    [HsrField(Order = 2)] public uint UseMultipleMax;
    public override uint GetId() => unchecked((uint)(UseDataID));
}
