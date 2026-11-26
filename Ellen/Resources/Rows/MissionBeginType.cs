// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MissionBeginType : int
{
    Unknown = 0,
    Auto = 1,
    Manual = 2,
    Client = 3,
    MultiSequence = 4,
    PlayerLevel = 5,
    WorldLevel = 6,
    MultiEvent = 7,
    HeroPathLevel = 9,
    SequenceNextDay = 10,
    CustomValue = 11,
    AnySequence = 12,
    MuseumPhaseRenewPointReach = 13,
    HeliobusPhaseReach = 14,
}
