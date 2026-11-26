// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class CakeConfigRow : ExcelRowBase
{
    [HsrField(Order = 10)] public string CatMatPath = "";
    [HsrField(Order = 7)] public uint[] CatMissedLines = [];
    [HsrField(Order = 6)] public uint[] CatCaughtLines = [];
    [HsrField(Order = 5)] public string CatCakeTailPath = "";
    [HsrField(Order = 3)] public string CatCakeHeadIcon = "";
    [HsrField(Order = 4)] public string CatCakeMiniIcon = "";
    [HsrField(Order = 11)] public string CakeDarkMatPath = "";
    [HsrField(Order = 9)] public HsrTextId RuanMadeCakeStory;
    [HsrField(Order = 2)] public HsrTextId RuanMadeCakeName;
    [HsrField(Order = 1)] public uint NPCID;
    [HsrField(Order = 8)] public uint CatTailColour;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)(ID));
}
