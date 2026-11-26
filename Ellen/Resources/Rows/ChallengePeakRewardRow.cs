// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengePeakRewardRow : ExcelRowBase
{
    [HsrField(Order = 2)] public ChallengePeakRewardType RewardType;
    [HsrField(Order = 1)] public uint RewardGroupID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public uint TypeValue;
    [HsrField(Order = 4)] public uint RewardID;
    public override uint GetId() => unchecked((uint)(ID));
}
