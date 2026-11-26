// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class NPCDataRow : ExcelRowBase
{
    [HsrField(Order = 4)] public string JsonPath = "";
    [HsrField(Order = 2)] public string ConfigEntityPath = "";
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public HsrTextId DefaultNPCTitle;
    [HsrField(Order = 6)] public uint SeriesID;
    [HsrField(Order = 5)] public NPCSubType SubType;
    [HsrField(Order = 1)] public HsrTextId DefaultNPCName;
    public override uint GetId() => unchecked((uint)(ID));
}
