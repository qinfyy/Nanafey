// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MazePlaneRow : ExcelRowBase
{
    [HsrField(Order = 7)] public uint[] FloorIDList = [];
    [HsrField(Order = 2)] public uint SubType;
    [HsrField(Order = 6)] public uint StartFloorID;
    [HsrField(Order = 5)] public HsrTextId PlaneName;
    [HsrField(Order = 3)] public uint MazePoolType;
    [HsrField(Order = 4)] public uint WorldID;
    [HsrField(Order = 0)] public uint PlaneID;
    [HsrField(Order = 1)] public PlaneType PlaneType;
    public override uint GetId() => unchecked((uint)(PlaneID));
}
