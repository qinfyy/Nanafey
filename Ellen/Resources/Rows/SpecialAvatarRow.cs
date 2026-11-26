// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class SpecialAvatarRow : ExcelRowBase
{
    [HsrField(Order = 19)] public string CustomSkillTreeKey = "";
    [HsrField(Order = 11)] public string AnchorName = "";
    [HsrField(Order = 15)] public uint[] ExRankIDList = [];
    [HsrField(Order = 10)] public string LevelAreaPrefab = "";
    [HsrField(Order = 37)] public string JsonPath = "";
    [HsrField(Order = 16)] public AbilityPropertyValue[] OverrideProperty = [];
    [HsrField(Order = 38)] public string AIPath = "";
    [HsrField(Order = 36)] public string PlayerJsonPath = "";
    [HsrField(Order = 35)] public string[] AbilityNameList = [];
    [HsrField(Order = 14)] public uint Rank;
    [HsrField(Order = 1)] public uint WorldLevel;
    [HsrField(Order = 21)] public uint EquipmentLevel;
    [HsrField(Order = 12)] public uint Level;
    [HsrField(Order = 23)] public uint EquipmentRank;
    [HsrField(Order = 30)] public bool HasJoinHint;
    [HsrField(Order = 31)] public bool HasLeaveHint;
    [HsrField(Order = 29)] public bool DisableSwitch;
    [HsrField(Order = 7)] public bool LockMazeSkill;
    [HsrField(Order = 32)] public uint MainMissionID;
    [HsrField(Order = 18)] public SkillTreeTemplateType SkillTreeTemplate;
    [HsrField(Order = 0)] public uint SpecialAvatarID;
    [HsrField(Order = 22)] public uint EquipmentPromotion;
    [HsrField(Order = 2)] public bool IsUseWorldLevel;
    [HsrField(Order = 28)] public bool IsAutoBattle;
    [HsrField(Order = 17)] public bool HaveActionDelay;
    [HsrField(Order = 20)] public uint EquipmentID;
    [HsrField(Order = 27)] public uint RelicSubValue;
    [HsrField(Order = 6)] public SpecialAvatarType Type;
    [HsrField(Order = 25)] public uint RelicPropertyTypeExtra;
    [HsrField(Order = 5)] public uint EnhancedID;
    [HsrField(Order = 4)] public uint AvatarID;
    [HsrField(Order = 33)] public uint PlaneID;
    [HsrField(Order = 9)] public uint AvatarSkinID;
    [HsrField(Order = 26)] public uint RelicMainValue;
    [HsrField(Order = 3)] public uint PlayerID;
    [HsrField(Order = 24)] public uint RelicPropertyType;
    [HsrField(Order = 13)] public uint Promotion;
    [HsrField(Order = 8)] public bool LockBattleInfo;
    [HsrField(Order = 34)] public bool IsProtected;
    public override uint GetId() => unchecked((uint)(SpecialAvatarID * 10 + WorldLevel));
}
