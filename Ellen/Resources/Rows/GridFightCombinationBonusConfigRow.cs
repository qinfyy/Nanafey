// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightCombinationBonusConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] BonusNumberList = [];
    [HsrField(Order = 1)] public uint[] CombinationBonusList = [];
    [HsrField(Order = 0)] public uint BonusID;
    public override uint GetId() => unchecked((uint)((int)BonusID));
}
