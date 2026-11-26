// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class PerformanceERow : ExcelRowBase
{
    [HsrField(Order = 4)] public string PerformanceCharacter = "";
    [HsrField(Order = 1)] public string PerformancePath = "";
    [HsrField(Order = 9)] public uint FloorID;
    [HsrField(Order = 8)] public uint PlaneID;
    [HsrField(Order = 6)] public StoryBlackType EndBlack;
    [HsrField(Order = 0)] public uint PerformanceID;
    [HsrField(Order = 5)] public StoryBlackType StartBlack;
    [HsrField(Order = 10)] public bool IsIntroDialogue;
    [HsrField(Order = 7)] public bool EndWithCrack;
    [HsrField(Order = 2)] public PerformanceSkipType IsSkip;
    [HsrField(Order = 3)] public PerformanceChangePlayerType ChangePlayerType;
    public override uint GetId() => unchecked((uint)(PerformanceID));
}
