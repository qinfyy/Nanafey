// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MonsterRank : int
{
    Unknow = 0,
    Minion = 1,
    MinionLv2 = 2,
    Elite = 3,
    LittleBoss = 4,
    BigBoss = 5,
}
