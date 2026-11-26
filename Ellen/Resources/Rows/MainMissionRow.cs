// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MainMissionRow : ExcelRowBase
{
    [HsrField(Order = 11)] public MissionCondition[] BeginParam = [];
    [HsrField(Order = 10)] public MissionCondition[] TakeParam = [];
    [HsrField(Order = 6)] public uint[] NextMainMissionList = [];
    [HsrField(Order = 20)] public uint[] SubRewardList = [];
    [HsrField(Order = 4)] public uint DisplayPriority;
    [HsrField(Order = 5)] public bool IsInRaid;
    [HsrField(Order = 3)] public uint WorldID;
    [HsrField(Order = 15)] public uint RewardID;
    [HsrField(Order = 17)] public uint MissionPack;
    [HsrField(Order = 8)] public LogicOperation TakeOperation;
    [HsrField(Order = 0)] public uint MainMissionID;
    [HsrField(Order = 9)] public LogicOperation BeginOperation;
    [HsrField(Order = 2)] public MainMissionSubType SubType;
    [HsrField(Order = 18)] public uint MissionStoryEvent;
    [HsrField(Order = 7)] public HsrTextId Name;
    [HsrField(Order = 19)] public uint ChapterID;
    [HsrField(Order = 14)] public uint MissionAdvance;
    [HsrField(Order = 12)] public uint NextTrackMainMission;
    [HsrField(Order = 13)] public uint TrackWeight;
    [HsrField(Order = 1)] public MainMissionType Type;
    [HsrField(Order = 16)] public uint DisplayRewardID;
    public override uint GetId() => unchecked((uint)(MainMissionID));
}
