// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum HealFormulaType : int
{
    HealByHealerAttack = 0,
    HealByHealerDefence = 1,
    HealByHealerMaxHP = 2,
    HealByTargetMaxHP = 3,
    HealByTargetMaxHPExceptDirtyHP = 4,
    HealByTargetLostHP = 5,
    HealByBaseValue = 6,
    HealByBaseValueWithBonus = 7,
}
