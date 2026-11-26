// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum GridFightTraitBonusType : int
{
    None = 0,
    Bonus = 1,
    Enhance = 2,
    TraitMemberPropertyRatio = 3,
    AllMemberPropertyRatio = 4,
}
