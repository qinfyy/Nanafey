// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightSettleRankRow : ExcelRowBase
{
    [HsrField(Order = 4)] public GridFightSettleRankType SettleRankType;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public HsrTextId RankName;
    [HsrField(Order = 1)] public uint Rank_LeftInterval;
    [HsrField(Order = 2)] public uint Rank_RightInterval;
    public override uint GetId() => unchecked((uint)((int)ID));
}
