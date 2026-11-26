// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarSkinRow : ExcelRowBase
{
    [HsrField(Order = 14)] public string WaitingAvatarHeadIconPath = "";
    [HsrField(Order = 17)] public string AvatarSideIconPath = "";
    [HsrField(Order = 15)] public string ActionAvatarHeadIconPath = "";
    [HsrField(Order = 31)] public string DressIconPath = "";
    [HsrField(Order = 19)] public string AvatarCutinBgImgPath = "";
    [HsrField(Order = 12)] public string DefaultAvatarHeadIconPath = "";
    [HsrField(Order = 29)] public string AdventureCharacterConfigOverrideJsonPath = "";
    [HsrField(Order = 18)] public string AvatarCutinImgPath = "";
    [HsrField(Order = 28)] public string SkinConfigPath = "";
    [HsrField(Order = 16)] public string SideAvatarHeadIconPath = "";
    [HsrField(Order = 11)] public string UltraSkillCutInPrefabPath = "";
    [HsrField(Order = 6)] public string FreeStyleCharacterID = "";
    [HsrField(Order = 10)] public string UIAvatarModelPath = "";
    [HsrField(Order = 13)] public string AdventureDefaultAvatarHeadIconPath = "";
    [HsrField(Order = 26)] public string ShopBgPath = "";
    [HsrField(Order = 8)] public string PlayerPrefabPath = "";
    [HsrField(Order = 20)] public string AvatarMiniIconPath = "";
    [HsrField(Order = 27)] public string GachaResultImgPath = "";
    [HsrField(Order = 7)] public string AvatarCutinFrontImgPath = "";
    [HsrField(Order = 9)] public string DefaultAvatarModelPath = "";
    [HsrField(Order = 30)] public string AudioEventTag = "";
    [HsrField(Order = 24)] public uint IntroDataID;
    [HsrField(Order = 22)] public uint ShowParam;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 21)] public PersonalizeShowType ShowType;
    [HsrField(Order = 23)] public uint PanelID;
    [HsrField(Order = 5)] public HsrTextId AvatarSkinSynopsis;
    [HsrField(Order = 2)] public AvatarSkinType Type;
    [HsrField(Order = 1)] public uint AvatarID;
    [HsrField(Order = 25)] public uint VideoID;
    [HsrField(Order = 3)] public uint PlayerCardID;
    [HsrField(Order = 4)] public HsrTextId ActivitySkinName;
    public override uint GetId() => unchecked((uint)(ID));
}
