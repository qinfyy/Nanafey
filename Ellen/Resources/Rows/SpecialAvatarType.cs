// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum SpecialAvatarType : int
{
    TYPE_NONE = 0,
    TYPE_TRIAL = 1,
    TYPE_MISSION = 2,
    TYPE_FAKE = 3,
    TYPE_PLOT = 4,
    TYPE_ACTIVITY_SUMMON = 5,
    TYPE_ACTIVITY_ELATION = 6,
    TYPE_ACTIVITY_FINALITY = 7,
}
