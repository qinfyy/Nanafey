// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MessageContactRow : ExcelRowBase
{
    [HsrField(Order = 2)] public string IconPath = "";
    [HsrField(Order = 4)] public uint ContactsType;
    [HsrField(Order = 1)] public HsrTextId Name;
    [HsrField(Order = 3)] public HsrTextId SignatureText;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 5)] public uint ContactsCamp;
    public override uint GetId() => unchecked((uint)(ID));
}
