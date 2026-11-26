// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ChallengePeakRewardType : int
{
    NONE = 0,
    MOB_PASS_REWARD = 1,
    MOB_STAR_REWARD = 2,
    BOSS_STAR_REWARD = 3,
    BOSS_STAR_LIMIT_REWARD = 4,
    BOSS_COLOR_TARGET_REWARD = 5,
}
