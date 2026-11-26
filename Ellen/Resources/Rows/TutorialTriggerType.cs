// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum TutorialTriggerType : int
{
    None = 0,
    TutorialFinish = 1,
    GetItem = 2,
    AnyAvatarToLevel = 3,
    GetAvatar = 4,
    FinishMainMission = 5,
    TaskUnlock = 6,
    TakeSubMission = 7,
    EnterBattle = 8,
    GetAnyLightCone = 9,
    AvatarInTeam = 10,
    EquipLightCone = 11,
    PlayerLevel = 12,
    GachaPoolValid = 13,
    TriggerPuzzle = 14,
    DestructProp = 15,
    OpenChest = 16,
    GetNewItemByType = 17,
    GameMode = 18,
    GetItemType = 19,
    ShowUIPage = 20,
    AvatarPromotion = 21,
    FinishQuest = 22,
    CarryMazeBuff = 23,
    HasBattlePass = 24,
    NotInGameMode = 25,
    ActivitySwitchBtnExist = 26,
    EnterBattleByStageType = 27,
    EnterBattleByChallengeType = 28,
    FinishSubMission = 29,
    ShowUIDialog = 30,
    OnMazeMainPage = 31,
    EnterBattleByChallengePeak = 32,
    EnterBattleByStageID = 33,
    ItemSubTypeCount = 34,
}
