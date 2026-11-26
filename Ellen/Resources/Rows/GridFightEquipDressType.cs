// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum GridFightEquipDressType : int
{
    DressRuleNotUnique = 0,
    DressRuleUnique = 1,
    DressRuleAllSlotEmpty = 2,
    DressRuleLeader = 3,
    DressRuleTraitOnly = 4,
    DressRuleUniqueAndExclusiveTrait = 5,
    DressRuleRoleOnly = 6,
}
