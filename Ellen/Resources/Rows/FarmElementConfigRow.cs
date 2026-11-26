// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class FarmElementConfigRow : ExcelRowBase
{
    [HsrField(Order = 7)] public AttackDamageType[] DamageType = [];
    [HsrField(Order = 9)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 3)] public uint[] DropList = [];
    [HsrField(Order = 1)] public uint WorldLevel;
    [HsrField(Order = 4)] public uint StaminaCost;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 10)] public uint StageID;
    [HsrField(Order = 5)] public uint MaxChallengeCnt;
    [HsrField(Order = 6)] public bool AutoObtainDamageType;
    [HsrField(Order = 2)] public uint MappingInfoID;
    [HsrField(Order = 8)] public HsrTextId BuffDesc;
    public override uint GetId() => unchecked((uint)(StageID));
}
