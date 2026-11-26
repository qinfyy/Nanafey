// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengePeakConfigRow : ExcelRowBase
{
    [HsrField(Order = 7)] public uint[] HPProgressValueList = [];
    [HsrField(Order = 6)] public uint[] ProgressValueList = [];
    [HsrField(Order = 3)] public AttackDamageType[] DamageType = [];
    [HsrField(Order = 2)] public uint[] NormalTargetList = [];
    [HsrField(Order = 4)] public uint[] EventIDList = [];
    [HsrField(Order = 5)] public uint[] TagList = [];
    [HsrField(Order = 1)] public HsrTextId Title;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)(ID));
}
