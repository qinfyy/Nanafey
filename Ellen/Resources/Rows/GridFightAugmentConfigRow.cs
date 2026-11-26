// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightAugmentConfigRow : ExcelRowBase
{
    [HsrField(Order = 8)] public uint[] ChapterLimitList = [];
    [HsrField(Order = 12)] public uint[] AugmentGameRefTrait = [];
    [HsrField(Order = 10)] public string JsonPath = "";
    [HsrField(Order = 6)] public string AugmentSearchKey = "";
    [HsrField(Order = 7)] public string MiniIconPath = "";
    [HsrField(Order = 11)] public HsrFixPoint[] EffectParamList = [];
    [HsrField(Order = 13)] public uint[] AugmentGameRefScore = [];
    [HsrField(Order = 5)] public string IconPath = "";
    [HsrField(Order = 1)] public uint CategoryID;
    [HsrField(Order = 2)] public GridFightAugmentQuality Quality;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 9)] public uint IsOCEffective;
    [HsrField(Order = 4)] public HsrTextId HexDesc;
    [HsrField(Order = 3)] public HsrTextId HexName;
    public override uint GetId() => unchecked((uint)((int)ID));
}
