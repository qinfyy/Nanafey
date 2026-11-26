// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengePeakGroupConfigRow : ExcelRowBase
{
    [HsrField(Order = 10)] public string ThemeIconPicPath = "";
    [HsrField(Order = 4)] public uint[] PreLevelIDList = [];
    [HsrField(Order = 11)] public string HandBookPanelBannerPath = "";
    [HsrField(Order = 7)] public string BossUI3DPrefabPath = "";
    [HsrField(Order = 12)] public string[] RankIconPathList = [];
    [HsrField(Order = 8)] public string BossUI3DAnimatorPath = "";
    [HsrField(Order = 9)] public string ThemePosterTabPicPath = "";
    [HsrField(Order = 1)] public HsrTextId Title;
    [HsrField(Order = 5)] public uint BossLevelID;
    [HsrField(Order = 13)] public uint HintGoodsID;
    [HsrField(Order = 6)] public uint RewardGroupID;
    [HsrField(Order = 2)] public uint RecommendID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public uint ActivityModule;
    public override uint GetId() => unchecked((uint)(ID));
}
