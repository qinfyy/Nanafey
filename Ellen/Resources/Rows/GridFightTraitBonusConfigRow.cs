// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightTraitBonusConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public HsrFixPoint[] TraitBonusParamList = [];
    [HsrField(Order = 4)] public uint[] BonusParamList = [];
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 2)] public GridFightTraitBonusType BonusType;
    [HsrField(Order = 1)] public uint BonusThreshold;
    public override uint GetId() => unchecked((uint)((int)ID));
}
