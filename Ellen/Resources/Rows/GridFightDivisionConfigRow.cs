// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightDivisionConfigRow : ExcelRowBase
{
    [HsrField(Order = 7)] public string DivisionShowPic = "";
    [HsrField(Order = 6)] public string DivisionIcon = "";
    [HsrField(Order = 5)] public uint[] DivisionRewardQuest = [];
    [HsrField(Order = 1)] public uint SeasonID;
    [HsrField(Order = 3)] public uint Progress;
    [HsrField(Order = 4)] public bool IsPromotion;
    [HsrField(Order = 8)] public HsrTextId DivisionName;
    [HsrField(Order = 2)] public uint DivisionLevel;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)((int)ID));
}
