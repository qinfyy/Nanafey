// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class FinishWayRow : ExcelRowBase
{
    [HsrField(Order = 11)] public ItemConfig[] ParamItemList = [];
    [HsrField(Order = 10)] public uint[] ParamIntList = [];
    [HsrField(Order = 9)] public string ParamStr1 = "";
    [HsrField(Order = 7)] public uint ParamInt2;
    [HsrField(Order = 6)] public uint ParamInt1;
    [HsrField(Order = 8)] public uint ParamInt3;
    [HsrField(Order = 3)] public uint MazeDimensionID;
    [HsrField(Order = 5)] public QuestParaType ParamType;
    [HsrField(Order = 4)] public QuestFinishType FinishType;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 12)] public uint Progress;
    [HsrField(Order = 1)] public uint MazePlaneID;
    [HsrField(Order = 2)] public uint MazeFloorID;
    [HsrField(Order = 13)] public bool IsBackTrack;
    public override uint GetId() => unchecked((uint)(ID));
}
