// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class PlayerLevelRow : ExcelRowBase
{
    [HsrField(Order = 4)] public uint RewardID;
    [HsrField(Order = 5)] public uint LevelRewardID;
    [HsrField(Order = 3)] public uint RewardStamina;
    [HsrField(Order = 2)] public uint StaminaLimit;
    [HsrField(Order = 0)] public uint Level;
    [HsrField(Order = 1)] public uint PlayerExp;
    public override uint GetId() => unchecked((uint)(Level));
}
