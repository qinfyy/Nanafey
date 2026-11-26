// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengeTargetConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public ChallengeType ChallengeTargetType;
    [HsrField(Order = 5)] public uint ChallengeTargetParam3;
    [HsrField(Order = 4)] public uint ChallengeTargetParam2;
    [HsrField(Order = 3)] public uint ChallengeTargetParam1;
    [HsrField(Order = 2)] public HsrTextId ChallengeTargetName;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 6)] public uint RewardID;
    public override uint GetId() => unchecked((uint)(ID));
}
