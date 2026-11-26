// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MatchThreeLevelRow : ExcelRowBase
{
    [HsrField(Order = 18)] public string LevelImage = "";
    [HsrField(Order = 19)] public uint[] VSTalkList = [];
    [HsrField(Order = 4)] public uint[] EnvironmentID = [];
    [HsrField(Order = 8)] public uint PlayerID;
    [HsrField(Order = 9)] public uint OpponentID;
    [HsrField(Order = 13)] public uint HPmax;
    [HsrField(Order = 0)] public uint LevelID;
    [HsrField(Order = 14)] public uint OpponentBirdID;
    [HsrField(Order = 15)] public uint PlayerBirdID;
    [HsrField(Order = 6)] public HsrTextId LevelDescription;
    [HsrField(Order = 11)] public uint LevelMission;
    [HsrField(Order = 3)] public uint RewardID;
    [HsrField(Order = 7)] public HsrTextId MissionDescription;
    [HsrField(Order = 16)] public HsrTextId VictoryDesc;
    [HsrField(Order = 12)] public uint TurnStep;
    [HsrField(Order = 2)] public uint UnlockID;
    [HsrField(Order = 1)] public uint Mode;
    [HsrField(Order = 10)] public uint GoMissionCondition;
    [HsrField(Order = 17)] public HsrTextId LoseDesc;
    [HsrField(Order = 5)] public HsrTextId LevelName;
    public override uint GetId() => unchecked((uint)(LevelID * 10 + Mode));
}
