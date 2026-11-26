// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengeGroupConfigRow : ExcelRowBase
{
    [HsrField(Order = 11)] public string TabPicPath = "";
    [HsrField(Order = 12)] public string TabPicSelectPath = "";
    [HsrField(Order = 14)] public string ThemePicPath = "";
    [HsrField(Order = 10)] public string BackGroundPath = "";
    [HsrField(Order = 9)] public uint WorldID;
    [HsrField(Order = 15)] public uint TierceID;
    [HsrField(Order = 5)] public uint ScheduleDataID;
    [HsrField(Order = 0)] public uint GroupID;
    [HsrField(Order = 6)] public uint MazeBuffID;
    [HsrField(Order = 8)] public uint MappingInfoID;
    [HsrField(Order = 7)] public uint MapEntranceID;
    [HsrField(Order = 3)] public uint PreMissionID;
    [HsrField(Order = 2)] public uint RewardLineGroupID;
    [HsrField(Order = 1)] public HsrTextId GroupName;
    [HsrField(Order = 4)] public uint GlobalScheduleID;
    [HsrField(Order = 13)] public ChallengeGroupType ChallengeGroupType;
    public override uint GetId() => unchecked((uint)(GroupID));
}
