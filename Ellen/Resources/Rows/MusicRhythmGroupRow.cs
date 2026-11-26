// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MusicRhythmGroupRow : ExcelRowBase
{
    [HsrField(Order = 5)] public uint[] RewardTrackIDList = [];
    [HsrField(Order = 9)] public string GroupCoverImgPath = "";
    [HsrField(Order = 16)] public float[] InputTimeList = [];
    [HsrField(Order = 18)] public float[] LongInputUpTimeList = [];
    [HsrField(Order = 17)] public float[] LongInputTimeList = [];
    [HsrField(Order = 10)] public string BGMpath = "";
    [HsrField(Order = 7)] public HsrTextId GroupDesc;
    [HsrField(Order = 8)] public HsrTextId MapName;
    [HsrField(Order = 15)] public uint EntityGroupMission;
    [HsrField(Order = 1)] public uint Phase;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 2)] public uint Index;
    [HsrField(Order = 12)] public uint EntranceID;
    [HsrField(Order = 14)] public uint EntityGroup;
    [HsrField(Order = 6)] public HsrTextId GroupName;
    [HsrField(Order = 13)] public uint MapInfoID;
    [HsrField(Order = 4)] public uint TakeMissionID;
    [HsrField(Order = 11)] public uint GotoID;
    [HsrField(Order = 3)] public uint UnlockSubMissionID;
    public override uint GetId() => unchecked((uint)(ID));
}
