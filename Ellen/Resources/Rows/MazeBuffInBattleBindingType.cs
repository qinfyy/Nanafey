// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum MazeBuffInBattleBindingType : int
{
    None = 0,
    StageAbility = 1,
    CharacterSkill = 2,
    CharacterAbility = 3,
    StageAbilityBeforeCharacterBorn = 4,
    StageAbilityAfterCharacterBorn = 5,
    CharacterSkillAdv = 6,
    CharacterAbilityAdv = 7,
    StageAbilityBeforeCharacterBorn2 = 8,
}
