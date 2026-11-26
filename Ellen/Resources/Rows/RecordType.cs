// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum RecordType : int
{
    None = 0,
    SingleHitCausesDamage = 1,
    SingleSkillCausesDamage = 2,
    SingleCure = 3,
    AvatarShield = 4,
    TotalLoginDays = 5,
    ConsecutiveLoginDays = 6,
    World3CollectionCnt = 7,
    World4CollectionCnt = 8,
    World5CollectionSceneCnt = 9,
    World5CollectionFiveDimCnt = 10,
}
