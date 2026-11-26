// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum BattleTargetConfigType : int
{
    Unknown = 0,
    ChallengeTarget = 1,
    PassTarget = 2,
}
