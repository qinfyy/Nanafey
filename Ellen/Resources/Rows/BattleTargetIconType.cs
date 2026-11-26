// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum BattleTargetIconType : int
{
    Star = 0,
    Round = 1,
    PeakBossStar = 2,
    PeakDifficultyBossStar = 3,
    TierceSpecialStar = 4,
}
