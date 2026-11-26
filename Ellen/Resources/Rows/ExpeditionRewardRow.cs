// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ExpeditionRewardRow : ExcelRowBase
{
    [HsrField(Order = 0)] public uint ExpeditionID;
    [HsrField(Order = 2)] public uint AvatarNum;
    [HsrField(Order = 1)] public uint Duration;
    [HsrField(Order = 4)] public uint ExtraRewardID;
    [HsrField(Order = 3)] public uint RewardID;
    public override uint GetId() => unchecked((uint)(ExpeditionID * 100 + Duration));
}
