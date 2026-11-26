// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightBasicBonusConfigRow : ExcelRowBase
{
    [HsrField(Order = 4)] public uint[] BonusTypeParamList = [];
    [HsrField(Order = 0)] public uint BonusID;
    [HsrField(Order = 1)] public uint Value;
    [HsrField(Order = 3)] public uint BonusTypeParam;
    [HsrField(Order = 2)] public GridFightBonusType BonusType;
    public override uint GetId() => unchecked((uint)((int)BonusID));
}
