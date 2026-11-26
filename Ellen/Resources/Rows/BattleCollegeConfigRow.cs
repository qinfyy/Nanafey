// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class BattleCollegeConfigRow : ExcelRowBase
{
    [HsrField(Order = 12)] public uint[] AimList = [];
    [HsrField(Order = 3)] public uint[] TrialAvatarList = [];
    [HsrField(Order = 10)] public string VideoCoverPath = "";
    [HsrField(Order = 8)] public HsrTextId StageIntroTitle;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 14)] public uint TutorialID;
    [HsrField(Order = 11)] public uint VideoAssetID;
    [HsrField(Order = 1)] public uint StageID;
    [HsrField(Order = 9)] public uint StageIntroDescIDList;
    [HsrField(Order = 13)] public uint RewardID;
    [HsrField(Order = 15)] public uint SortID;
    [HsrField(Order = 6)] public uint BattleAreaGroupID;
    [HsrField(Order = 4)] public uint PlaneID;
    [HsrField(Order = 7)] public uint BattleAreaID;
    [HsrField(Order = 5)] public uint FloorID;
    [HsrField(Order = 2)] public uint TutorialTypeGroupID;
    public override uint GetId() => unchecked((uint)(ID));
}
