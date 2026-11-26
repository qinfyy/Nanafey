// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightRoleStarConfigRow : ExcelRowBase
{
    [HsrField(Order = 9)] public HsrFixPoint[] BackParamList = [];
    [HsrField(Order = 28)] public uint[] BackShowSkillIDList = [];
    [HsrField(Order = 12)] public AvatarPropertyValue[] GeneralPropertyModifyList = [];
    [HsrField(Order = 4)] public uint[] SkillOverrideDest = [];
    [HsrField(Order = 3)] public uint[] SkillOverrideSrc = [];
    [HsrField(Order = 8)] public string BackAbilityName = "";
    [HsrField(Order = 27)] public uint[] BESkillIDList = [];
    [HsrField(Order = 5)] public uint[] FrontShowSkillIDList = [];
    [HsrField(Order = 13)] public HsrFixPoint[] ShowStanceList = [];
    [HsrField(Order = 10)] public string JsonOverrideConfig = "";
    [HsrField(Order = 11)] public string AIPath = "";
    [HsrField(Order = 19)] public HsrFixPoint BackInitialSP;
    [HsrField(Order = 17)] public HsrFixPoint BackEnergyBar;
    [HsrField(Order = 14)] public HsrFixPoint StanceDamageDisplay;
    [HsrField(Order = 16)] public HsrFixPoint BackSpeedAddedRatio;
    [HsrField(Order = 6)] public HsrTextId FrontOneWordDesc;
    [HsrField(Order = 24)] public HsrFixPoint LuckDamage;
    [HsrField(Order = 15)] public HsrFixPoint BackSpeedRewrite;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public uint Star;
    [HsrField(Order = 18)] public HsrFixPoint BackMaxSP;
    [HsrField(Order = 21)] public HsrFixPoint FrontPowerBase;
    [HsrField(Order = 7)] public HsrTextId BackOneWordDesc;
    [HsrField(Order = 22)] public HsrFixPoint BackPowerBase;
    [HsrField(Order = 2)] public uint BEID;
    [HsrField(Order = 23)] public HsrFixPoint LuckChance;
    [HsrField(Order = 20)] public HsrFixPoint BackInitialEnergyBar;
    [HsrField(Order = 26)] public HsrFixPoint ExtraShieldBase;
    [HsrField(Order = 25)] public HsrFixPoint ExtraHealBase;
    public override uint GetId() => unchecked((uint)((int)ID));
}
