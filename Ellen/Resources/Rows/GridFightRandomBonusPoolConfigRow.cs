// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightRandomBonusPoolConfigRow : ExcelRowBase
{
    // 以下仅为原生运行时派生状态，不属于 bytes：_RuntimeRandomWeightArr, _RuntimeRandomRecordArr。
    [HsrField(Order = 4)] public uint[] BonusWeightList = [];
    [HsrField(Order = 3)] public uint[] BonusMaxNumberList = [];
    [HsrField(Order = 2)] public uint[] BonusList = [];
    [HsrField(Order = 0)] public uint RandomBonusID;
    [HsrField(Order = 1)] public uint TotalValue;
    public override uint GetId() => unchecked((uint)RandomBonusID);
}
