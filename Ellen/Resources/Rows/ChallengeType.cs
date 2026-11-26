// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum ChallengeType : int
{
    None = 0,
    ROUNDS = 1,
    DEAD_AVATAR = 2,
    KILL_MONSTER = 3,
    AVATAR_BASE_TYPE_MORE = 4,
    AVATAR_BASE_TYPE_LESS = 5,
    ROUNDS_LEFT = 6,
    TOTAL_SCORE = 7,
}
