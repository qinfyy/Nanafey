// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum RaidConfigType : int
{
    None = 0,
    Mission = 1,
    Relic = 2,
    Challenge = 3,
    TreasureChallenge = 4,
    PunkLord = 5,
    SaveMission = 6,
    Trial = 7,
    EquilibriumTrial = 8,
    Heliobus = 9,
    ActivityRaidCollection = 10,
    ClockPark = 11,
}
