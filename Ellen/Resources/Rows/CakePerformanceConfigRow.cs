// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class CakePerformanceConfigRow : ExcelRowBase
{
    [HsrField(Order = 4)] public string MoviePicPath = "";
    [HsrField(Order = 2)] public uint[] ActorsList = [];
    [HsrField(Order = 3)] public uint PerformanceID;
    [HsrField(Order = 5)] public uint QuestID;
    [HsrField(Order = 1)] public HsrTextId PerformanceName;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)(ID));
}
