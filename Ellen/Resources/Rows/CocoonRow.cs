// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class CocoonRow : ExcelRowBase
{
    [HsrField(Order = 12)] public int[] OpenDate = [];
    [HsrField(Order = 8)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 9)] public uint[] DropList = [];
    [HsrField(Order = 14)] public AttackDamageType[] DamageType = [];
    [HsrField(Order = 6)] public uint[] StageIDList = [];
    [HsrField(Order = 11)] public uint MaxChallengeCnt;
    [HsrField(Order = 13)] public bool AutoObtainDamageType;
    [HsrField(Order = 5)] public uint StageID;
    [HsrField(Order = 2)] public uint PropID;
    [HsrField(Order = 7)] public HsrTextId BuffDesc;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public CocoonType CocoonType;
    [HsrField(Order = 4)] public uint MappingInfoID;
    [HsrField(Order = 1)] public uint WorldLevel;
    [HsrField(Order = 15)] public FarmTypeConfig FarmType;
    [HsrField(Order = 10)] public uint StaminaCost;
    public override uint GetId() => unchecked((uint)(ID * 100 + WorldLevel));
}
