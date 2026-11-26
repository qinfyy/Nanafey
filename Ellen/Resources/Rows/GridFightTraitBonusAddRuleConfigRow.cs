// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightTraitBonusAddRuleConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] ParamList = [];
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public GridFightTraitBonusAddType TraitBonusType;
    public override uint GetId() => unchecked((uint)((int)ID));
}
