// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RaidConfigRow : ExcelRowBase
{
    [HsrField(Order = 22)] public uint[] MainMissionIDList = [];
    [HsrField(Order = 16)] public uint[] LimitIDList = [];
    [HsrField(Order = 3)] public uint[] UnlockWorldLevel = [];
    [HsrField(Order = 27)] public string EntrancePageBGImagePath = "";
    [HsrField(Order = 15)] public uint[] TeamLimitIDList = [];
    [HsrField(Order = 21)] public uint[] TrialAvatarList = [];
    [HsrField(Order = 30)] public uint[] RaidTargetID = [];
    [HsrField(Order = 7)] public uint[] MonsterHideList = [];
    [HsrField(Order = 6)] public uint[] MonsterList = [];
    [HsrField(Order = 2)] public RaidTagType[] RaidTagList = [];
    [HsrField(Order = 29)] public AttackDamageType[] DamageType = [];
    [HsrField(Order = 14)] public HsrFixPoint[] BuffParamList = [];
    [HsrField(Order = 18)] public uint[] RewardList = [];
    [HsrField(Order = 17)] public RaidRecoverType[] RecoverType = [];
    [HsrField(Order = 33)] public RaidEnterType EnterType;
    [HsrField(Order = 23)] public uint MainMissionIDBefore;
    [HsrField(Order = 0)] public uint RaidID;
    [HsrField(Order = 5)] public uint MappingInfoID;
    [HsrField(Order = 31)] public bool LockCaptain;
    [HsrField(Order = 25)] public bool IsEntryByProp;
    [HsrField(Order = 28)] public bool AutoObtainDamageType;
    [HsrField(Order = 19)] public RaidTeamType TeamType;
    [HsrField(Order = 20)] public int RecommendLevel;
    [HsrField(Order = 4)] public RaidConfigType Type;
    [HsrField(Order = 12)] public uint FinishEntranceID;
    [HsrField(Order = 35)] public uint DifficultyAdjustmentType;
    [HsrField(Order = 9)] public uint DisplayEventID;
    [HsrField(Order = 32)] public uint LockCaptainAvatarID;
    [HsrField(Order = 8)] public bool IsShowMonsterSummon;
    [HsrField(Order = 36)] public bool SkipJoinLineup;
    [HsrField(Order = 34)] public bool IsHiddenAreaMap;
    [HsrField(Order = 26)] public bool SkipRewardOnFinish;
    [HsrField(Order = 24)] public uint MainMissionIDAfter;
    [HsrField(Order = 1)] public uint HardLevel;
    [HsrField(Order = 11)] public HsrTextId RaidDesc;
    [HsrField(Order = 13)] public HsrTextId BuffDesc;
    [HsrField(Order = 10)] public HsrTextId RaidName;
    public override uint GetId() => unchecked((uint)(RaidID * 100 + HardLevel));
}
