// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MonsterTemplateRow : ExcelRowBase
{
    [HsrField(Order = 11)] public string ManikinImagePath = "";
    [HsrField(Order = 29)] public string AIPath = "";
    [HsrField(Order = 14)] public string ManikinPrefabPath = "";
    [HsrField(Order = 10)] public string ImagePath = "";
    [HsrField(Order = 4)] public uint[] NPCMonsterList = [];
    [HsrField(Order = 30)] public DKNHMEHFNDB[] AISkillSequence = [];
    [HsrField(Order = 15)] public string ManikinConfigPath = "";
    [HsrField(Order = 1)] public HsrTextId[] MonsterStrategy = [];
    [HsrField(Order = 9)] public string RoundIconPath = "";
    [HsrField(Order = 13)] public string PrefabPath = "";
    [HsrField(Order = 8)] public string IconPath = "";
    [HsrField(Order = 12)] public string JsonConfig = "";
    [HsrField(Order = 20)] public HsrFixPoint StanceBase;
    [HsrField(Order = 26)] public HsrFixPoint InitialDelayRatio;
    [HsrField(Order = 0)] public HsrTextId MonsterName;
    [HsrField(Order = 25)] public HsrFixPoint StanceModifyValue;
    [HsrField(Order = 28)] public AttackDamageType StanceType;
    [HsrField(Order = 27)] public int StanceCount;
    [HsrField(Order = 22)] public HsrFixPoint CriticalDamageBase;
    [HsrField(Order = 6)] public uint TemplateGroupID;
    [HsrField(Order = 31)] public uint NatureID;
    [HsrField(Order = 18)] public HsrFixPoint HPBase;
    [HsrField(Order = 19)] public HsrFixPoint SpeedBase;
    [HsrField(Order = 7)] public int AtlasSortID;
    [HsrField(Order = 3)] public MonsterRank Rank;
    [HsrField(Order = 23)] public HsrFixPoint StatusResistanceBase;
    [HsrField(Order = 17)] public HsrFixPoint DefenceBase;
    [HsrField(Order = 32)] public HsrFixPoint MinimumFatigueRatio;
    [HsrField(Order = 16)] public HsrFixPoint AttackBase;
    [HsrField(Order = 5)] public uint MonsterCampID;
    [HsrField(Order = 2)] public uint MonsterTemplateID;
    [HsrField(Order = 21)] public HsrFixPoint CriticalChanceBase;
    [HsrField(Order = 24)] public HsrFixPoint SpeedModifyValue;
    public override uint GetId() => unchecked((uint)(MonsterTemplateID));
}
