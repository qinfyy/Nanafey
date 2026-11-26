// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MessageItemRow : ExcelRowBase
{
    [HsrField(Order = 7)] public uint[] NextItemIDList = [];
    [HsrField(Order = 2)] public SenderType Sender;
    [HsrField(Order = 8)] public uint SectionID;
    [HsrField(Order = 1)] public uint ContactsID;
    [HsrField(Order = 3)] public MessageItemType ItemType;
    [HsrField(Order = 6)] public HsrTextId OptionText;
    [HsrField(Order = 5)] public uint ItemContentID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 4)] public HsrTextId MainText;
    public override uint GetId() => unchecked((uint)(ID));
}
