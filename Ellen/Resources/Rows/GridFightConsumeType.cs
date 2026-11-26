// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum GridFightConsumeType : int
{
    Remove = 0,
    Roll = 1,
    Upgrade = 2,
    Copy = 3,
    GainRecommendEquip = 4,
    UpgradeByRefresh = 5,
    SpotLight = 6,
    UpgradeChimera = 7,
    CopyChimera = 8,
}
