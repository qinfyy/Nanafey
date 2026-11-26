// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MarbleMatchInfoConfigRow : ExcelRowBase
{
    [HsrField(Order = 11)] public uint[] BanSealList = [];
    [HsrField(Order = 13)] public uint[] ANpcIds = [];
    [HsrField(Order = 14)] public uint[] BNpcIds = [];
    [HsrField(Order = 7)] public HsrTextId Name;
    [HsrField(Order = 3)] public MarblePhaseType PhaseID;
    [HsrField(Order = 4)] public uint Round;
    [HsrField(Order = 2)] public uint LevelID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 9)] public uint AIRank;
    [HsrField(Order = 10)] public uint FirstType;
    [HsrField(Order = 1)] public uint CanGoMatchSubMission;
    [HsrField(Order = 12)] public uint CustomID;
    [HsrField(Order = 6)] public uint PerformanceID;
    [HsrField(Order = 8)] public uint PlayerID;
    [HsrField(Order = 5)] public uint Reward;
    public override uint GetId() => unchecked((uint)(ID));
}
