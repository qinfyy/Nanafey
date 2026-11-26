// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MessageSectionRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint[] StartMessageItemIDList = [];
    [HsrField(Order = 3)] public uint MainMissionLink;
    [HsrField(Order = 2)] public bool IsPerformMessage;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)(ID));
}
