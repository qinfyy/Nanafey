// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarRow : ExcelRowBase
{
    [HsrField(Order = 31)] public ElementResistanceConfig[] DamageTypeResistance = [];
    [HsrField(Order = 35)] public string AvatarCutinImgPath = "";
    [HsrField(Order = 26)] public string UIAvatarModelPath = "";
    [HsrField(Order = 37)] public string AvatarCutinFrontImgPath = "";
    [HsrField(Order = 33)] public string SideAvatarHeadIconPath = "";
    [HsrField(Order = 20)] public string DefaultAvatarHeadIconPath = "";
    [HsrField(Order = 19)] public string DefaultAvatarModelPath = "";
    [HsrField(Order = 25)] public string UltraSkillCutInPrefabPath = "";
    [HsrField(Order = 4)] public string AvatarVOTag = "";
    [HsrField(Order = 23)] public string AvatarGachaResultImgPath = "";
    [HsrField(Order = 8)] public string JsonPath = "";
    [HsrField(Order = 21)] public string AvatarSideIconPath = "";
    [HsrField(Order = 15)] public uint[] RankIDList = [];
    [HsrField(Order = 27)] public string ManikinJsonPath = "";
    [HsrField(Order = 16)] public uint[] SkillList = [];
    [HsrField(Order = 36)] public string AvatarCutinBgImgPath = "";
    [HsrField(Order = 29)] public string AIPath = "";
    [HsrField(Order = 22)] public string AvatarMiniIconPath = "";
    [HsrField(Order = 30)] public string SkilltreePrefabPath = "";
    [HsrField(Order = 24)] public string ActionAvatarHeadIconPath = "";
    [HsrField(Order = 18)] public AvatarBaseType[] SubAvatarTypeList = [];
    [HsrField(Order = 34)] public string WaitingAvatarHeadIconPath = "";
    [HsrField(Order = 3)] public uint AdventurePlayerID;
    [HsrField(Order = 32)] public bool Release;
    [HsrField(Order = 14)] public uint MaxRank;
    [HsrField(Order = 17)] public AvatarBaseType AvatarBaseType;
    [HsrField(Order = 7)] public HsrTextId AvatarInitialSkinDesc;
    [HsrField(Order = 10)] public AttackDamageType DamageType;
    [HsrField(Order = 9)] public uint NatureID;
    [HsrField(Order = 13)] public uint MaxPromotion;
    [HsrField(Order = 5)] public CombatPowerAvatarRarityType Rarity;
    [HsrField(Order = 12)] public uint ExpGroup;
    [HsrField(Order = 0)] public uint AvatarID;
    [HsrField(Order = 38)] public HsrTextId AvatarCutinIntroText;
    [HsrField(Order = 11)] public HsrFixPoint SPNeed;
    [HsrField(Order = 28)] public HsrTextId AvatarDesc;
    [HsrField(Order = 2)] public HsrTextId AvatarFullName;
    [HsrField(Order = 1)] public HsrTextId AvatarName;
    [HsrField(Order = 6)] public HsrTextId AvatarInitialSkinName;
    public override uint GetId() => unchecked((uint)(AvatarID));
}
