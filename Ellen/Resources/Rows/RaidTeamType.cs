// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum RaidTeamType : int
{
    None = 0,
    Player = 1,
    Trial = 2,
    TrialAndPlayer = 3,
    TrialOnly = 4,
    TrialOrPlayer = 5,
}
