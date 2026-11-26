// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MessageGroupRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] MessageSectionIDList = [];
    [HsrField(Order = 1)] public uint MessageContactsID;
    [HsrField(Order = 3)] public uint ActivityModuleID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 4)] public bool IsChatGroup;
    public override uint GetId() => unchecked((uint)(ID));
}
