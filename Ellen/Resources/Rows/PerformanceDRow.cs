// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class PerformanceDRow : ExcelRowBase
{
    [HsrField(Order = 1)] public string PerformancePath = "";
    [HsrField(Order = 4)] public string PerformanceCharacter = "";
    [HsrField(Order = 0)] public uint PerformanceID;
    [HsrField(Order = 6)] public StoryBlackType EndBlack;
    [HsrField(Order = 8)] public uint PlaneID;
    [HsrField(Order = 9)] public uint FloorID;
    [HsrField(Order = 2)] public PerformanceSkipType IsSkip;
    [HsrField(Order = 3)] public PerformanceChangePlayerType ChangePlayerType;
    [HsrField(Order = 10)] public uint GroupID;
    [HsrField(Order = 5)] public StoryBlackType StartBlack;
    [HsrField(Order = 7)] public bool EndWithCrack;
    public override uint GetId() => unchecked((uint)(PerformanceID));
}
