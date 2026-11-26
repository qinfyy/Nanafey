// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightSeasonTalentConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public uint[] NextTalentIDList = [];
    [HsrField(Order = 4)] public uint[] PreTalentIDList = [];
    [HsrField(Order = 6)] public string IconPath = "";
    [HsrField(Order = 7)] public string JsonPath = "";
    [HsrField(Order = 9)] public HsrFixPoint[] EffectParamList = [];
    [HsrField(Order = 2)] public uint IsImportant;
    [HsrField(Order = 1)] public uint SeasonID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 11)] public HsrTextId EffectTitle;
    [HsrField(Order = 10)] public HsrTextId EffectTag;
    [HsrField(Order = 5)] public uint Cost;
    [HsrField(Order = 8)] public uint IsOCEffective;
    [HsrField(Order = 12)] public HsrTextId EffectDesc;
    public override uint GetId() => unchecked((uint)((int)ID));
}
