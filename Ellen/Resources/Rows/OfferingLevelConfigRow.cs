// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class OfferingLevelConfigRow : ExcelRowBase
{
    [HsrField(Order = 5)] public uint UnlockID;
    [HsrField(Order = 2)] public OfferingRewardType Type;
    [HsrField(Order = 4)] public uint ItemCost;
    [HsrField(Order = 0)] public uint TypeID;
    [HsrField(Order = 3)] public uint RewardID;
    [HsrField(Order = 1)] public uint Level;
    public override uint GetId() => unchecked((uint)(TypeID * 1000 + Level));
}
