// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum QuestUnlockType : int
{
    Unknown = 0,
    AutoUnlock = 1,
    FinishQuest = 2,
    FinishMission = 3,
    BattlePassWeekly = 4,
    ManualUnlock = 5,
    CakeCatchNotFinish = 6,
}
