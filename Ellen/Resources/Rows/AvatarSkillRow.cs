// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarSkillRow : ExcelRowBase
{
    [HsrField(Order = 8)] public string SkillIcon = "";
    [HsrField(Order = 17)] public uint[] RelatedExRankIDList = [];
    [HsrField(Order = 20)] public HsrFixPoint[] ShowStanceList = [];
    [HsrField(Order = 34)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 22)] public GHPFNOBNMAJ[] ShowHealList = [];
    [HsrField(Order = 12)] public string[] LevelUpCostList = [];
    [HsrField(Order = 7)] public string SkillTriggerKey = "";
    [HsrField(Order = 35)] public HsrFixPoint[] SimpleParamList = [];
    [HsrField(Order = 16)] public uint[] RatedRankID = [];
    [HsrField(Order = 18)] public uint[] ExtraEffectIDList = [];
    [HsrField(Order = 19)] public uint[] SimpleExtraEffectIDList = [];
    [HsrField(Order = 15)] public uint[] RatedSkillTreeID = [];
    [HsrField(Order = 9)] public string UltraSkillIcon = "";
    [HsrField(Order = 21)] public PMOFCNKNJCA[] ShowDamageList = [];
    [HsrField(Order = 38)] public SkillEffect SkillEffect;
    [HsrField(Order = 37)] public AttackType AttackType;
    [HsrField(Order = 27)] public HsrFixPoint SPNeed;
    [HsrField(Order = 4)] public SkillCategory SkillCategory;
    [HsrField(Order = 3)] public HsrTextId SkillTypeDesc;
    [HsrField(Order = 29)] public HsrFixPoint SPMultipleRatio;
    [HsrField(Order = 5)] public uint Level;
    [HsrField(Order = 0)] public uint SkillID;
    [HsrField(Order = 13)] public HsrTextId SkillDesc;
    [HsrField(Order = 32)] public HsrTextId SkillNeed;
    [HsrField(Order = 24)] public int CoolDown;
    [HsrField(Order = 28)] public int StanceDamageDisplay;
    [HsrField(Order = 31)] public HsrFixPoint BPAdd;
    [HsrField(Order = 39)] public HsrFixPoint SkillComboValueDelta;
    [HsrField(Order = 14)] public HsrTextId SimpleSkillDesc;
    [HsrField(Order = 1)] public HsrTextId SkillName;
    [HsrField(Order = 33)] public HsrFixPoint DelayRatio;
    [HsrField(Order = 10)] public uint LevelUpLevelCond;
    [HsrField(Order = 40)] public bool HideInUI;
    [HsrField(Order = 30)] public HsrFixPoint BPNeed;
    [HsrField(Order = 25)] public HsrFixPoint SPAdd;
    [HsrField(Order = 26)] public HsrFixPoint SPBase;
    [HsrField(Order = 23)] public int InitCoolDown;
    [HsrField(Order = 6)] public uint MaxLevel;
    [HsrField(Order = 2)] public HsrTextId SkillTag;
    [HsrField(Order = 36)] public AttackDamageType StanceDamageType;
    [HsrField(Order = 11)] public uint LevelUpRankCond;
    public override uint GetId() => unchecked((uint)((int)SkillID));
}
