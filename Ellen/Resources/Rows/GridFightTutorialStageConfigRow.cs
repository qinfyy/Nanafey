// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightTutorialStageConfigRow : ExcelRowBase
{
    [HsrField(Order = 15)] public string JsonPath = "";
    [HsrField(Order = 13)] public JKFAMDHMLBC[] ForbiddenSellRoleList = [];
    [HsrField(Order = 14)] public AOBAIBBHDEL[] ForbiddenAutoOpenShopNodeList = [];
    [HsrField(Order = 4)] public uint IsEnemyShow;
    [HsrField(Order = 5)] public uint IsInitialSupply;
    [HsrField(Order = 12)] public uint ForbiddenSellRoleBeforeSectionId;
    [HsrField(Order = 11)] public uint ForbiddenSellRoleBeforeChapterId;
    [HsrField(Order = 9)] public uint IsBossToastShow;
    [HsrField(Order = 6)] public uint IsRouteShow;
    [HsrField(Order = 3)] public uint IsPortal;
    [HsrField(Order = 7)] public uint IsAlltrial;
    [HsrField(Order = 8)] public uint IsEquipRecommendShow;
    [HsrField(Order = 0)] public uint DivisionID;
    [HsrField(Order = 2)] public HsrTextId TutorialStageName;
    [HsrField(Order = 1)] public uint RewardQuest;
    [HsrField(Order = 10)] public uint ForbiddenBattleFail;
    public override uint GetId() => unchecked((uint)DivisionID);
}
