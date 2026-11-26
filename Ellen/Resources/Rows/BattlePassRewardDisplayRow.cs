// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class BattlePassRewardDisplayRow : ExcelRowBase
{
    [HsrField(Order = 2)] public string RewardIcon = "";
    [HsrField(Order = 1)] public uint RewardItem;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public bool NumShow;
    [HsrField(Order = 4)] public bool IsNew;
    public override uint GetId() => unchecked((uint)(ID));
}
