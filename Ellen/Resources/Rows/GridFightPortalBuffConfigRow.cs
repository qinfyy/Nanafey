// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightPortalBuffConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public string JsonPath = "";
    [HsrField(Order = 9)] public uint[] PortalGameRefTrait = [];
    [HsrField(Order = 5)] public string IconPath = "";
    [HsrField(Order = 11)] public uint[] DelayedShowBonus = [];
    [HsrField(Order = 10)] public uint[] PortalGameRefScore = [];
    [HsrField(Order = 13)] public uint[] ShowNpcIDList = [];
    [HsrField(Order = 7)] public uint[] ShowBonusIDList = [];
    [HsrField(Order = 2)] public HsrFixPoint[] EffectParamList = [];
    [HsrField(Order = 4)] public HsrTextId PortalBuffDesc;
    [HsrField(Order = 3)] public HsrTextId PortalBuffTitle;
    [HsrField(Order = 12)] public bool IfInBook;
    [HsrField(Order = 8)] public uint IsOCEffective;
    [HsrField(Order = 6)] public uint ShowBonusID;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)((int)ID));
}
