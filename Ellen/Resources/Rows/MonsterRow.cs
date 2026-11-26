// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MonsterRow : ExcelRowBase
{
    // 以下仅为原生运行时派生状态，不属于 bytes：_ExpandedDataRowCache, _IsCached。
    [HsrField(Order = 25)] public string[] CustomValueTags = [];
    [HsrField(Order = 31)] public DKNHMEHFNDB[] OverrideAISkillSequence = [];
    [HsrField(Order = 34)] public PNIHHKFGKPN[] OverrideSkillParams = [];
    [HsrField(Order = 27)] public JDOFOPKMEFJ[] DynamicValues = [];
    [HsrField(Order = 3)] public HsrTextId[] MonsterStrategy = [];
    [HsrField(Order = 30)] public string OverrideAIPath = "";
    [HsrField(Order = 26)] public AOKFCBEPNNA[] CustomValues = [];
    [HsrField(Order = 29)] public uint[] RecommendTagList = [];
    [HsrField(Order = 22)] public AttackDamageType[] StanceWeakList = [];
    [HsrField(Order = 33)] public uint[] SkillList = [];
    [HsrField(Order = 28)] public uint[] SummonIDList = [];
    [HsrField(Order = 23)] public ElementResistanceConfig[] DamageTypeResistance = [];
    [HsrField(Order = 32)] public string[] AbilityNameList = [];
    [HsrField(Order = 24)] public MonsterResistEntry[] DebuffResist = [];
    [HsrField(Order = 4)] public HsrTextId MonsterTips;
    [HsrField(Order = 8)] public uint HardLevelGroup;
    [HsrField(Order = 5)] public uint MonsterID;
    [HsrField(Order = 11)] public HsrFixPoint AttackModifyRatio;
    [HsrField(Order = 0)] public HsrTextId MonsterName;
    [HsrField(Order = 17)] public HsrFixPoint DefenceModifyValue;
    [HsrField(Order = 1)] public HsrTextId MonsterIntroduction;
    [HsrField(Order = 14)] public HsrFixPoint SpeedModifyRatio;
    [HsrField(Order = 6)] public uint MonsterTemplateID;
    [HsrField(Order = 16)] public HsrFixPoint AttackModifyValue;
    [HsrField(Order = 7)] public uint EliteGroup;
    [HsrField(Order = 10)] public uint MonsterType;
    [HsrField(Order = 19)] public HsrFixPoint SpeedModifyValue;
    [HsrField(Order = 13)] public HsrFixPoint HPModifyRatio;
    [HsrField(Order = 20)] public HsrFixPoint StanceModifyValue;
    [HsrField(Order = 12)] public HsrFixPoint DefenceModifyRatio;
    [HsrField(Order = 9)] public uint Level;
    [HsrField(Order = 21)] public int StanceCountDelta;
    [HsrField(Order = 15)] public HsrFixPoint StanceModifyRatio;
    [HsrField(Order = 18)] public HsrFixPoint HPModifyValue;
    [HsrField(Order = 2)] public HsrTextId MonsterBattleIntroduction;
    public override uint GetId() => unchecked((uint)(MonsterID));
}
