// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightEnhanceConfigRow : ExcelRowBase
{
    [HsrField(Order = 6)] public HsrFixPoint[] EffectParamList = [];
    [HsrField(Order = 10)] public string IconPath = "";
    [HsrField(Order = 2)] public uint[] PrevEnhanceIDList = [];
    [HsrField(Order = 5)] public string JsonPath = "";
    [HsrField(Order = 4)] public GridFightSelectEnhanceConditionType SelectCondition;
    [HsrField(Order = 1)] public uint GroupID;
    [HsrField(Order = 8)] public HsrTextId EnhanceName;
    [HsrField(Order = 3)] public uint Cost;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 7)] public HsrTextId EnhanceDesc;
    [HsrField(Order = 9)] public HsrTextId EnhanceSimpleDesc;
    public override uint GetId() => unchecked((uint)((int)ID));
}
