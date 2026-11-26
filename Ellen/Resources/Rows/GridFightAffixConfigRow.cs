// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightAffixConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] RuleParamList = [];
    [HsrField(Order = 3)] public string JsonPath = "";
    [HsrField(Order = 7)] public string IconPath = "";
    [HsrField(Order = 4)] public HsrFixPoint[] EffectParamList = [];
    [HsrField(Order = 6)] public HsrTextId AffixDesc;
    [HsrField(Order = 5)] public HsrTextId AffixName;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public GridFightAffixRule AffixRule;
    public override uint GetId() => unchecked((uint)((int)ID));
}
