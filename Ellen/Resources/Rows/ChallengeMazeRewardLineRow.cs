// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengeMazeRewardLineRow : ExcelRowBase
{
    [HsrField(Order = 0)] public uint GroupID;
    [HsrField(Order = 2)] public uint RewardID;
    [HsrField(Order = 1)] public uint StarCount;
    public override uint GetId() => unchecked((uint)((GroupID << 16) + StarCount));
}
