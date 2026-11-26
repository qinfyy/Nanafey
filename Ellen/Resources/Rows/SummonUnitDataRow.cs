// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class SummonUnitDataRow : ExcelRowBase
{
    [HsrField(Order = 2)] public string JsonPath = "";
    [HsrField(Order = 1)] public HsrTextId DefaultName;
    [HsrField(Order = 9)] public SummonUnitUniqueGroup UniqueGroup;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public bool IsClient;
    [HsrField(Order = 6)] public bool RemoveMazeBuffOnDestroy;
    [HsrField(Order = 4)] public bool IsTeamSummon;
    [HsrField(Order = 5)] public bool DestroyOnEnterBattle;
    [HsrField(Order = 7)] public uint MaxSummonCount;
    [HsrField(Order = 8)] public SummonerType SummonerType;
    public override uint GetId() => unchecked((uint)(ID));
}
