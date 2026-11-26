// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MapEntryRow : ExcelRowBase
{
    [HsrField(Order = 6)] public uint[] BeginMainMissionList = [];
    [HsrField(Order = 7)] public uint[] FinishMainMissionList = [];
    [HsrField(Order = 8)] public uint[] FinishSubMissionList = [];
    [HsrField(Order = 3)] public uint FloorID;
    [HsrField(Order = 1)] public MapEntryType EntranceType;
    [HsrField(Order = 2)] public uint PlaneID;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 5)] public uint StartAnchorID;
    [HsrField(Order = 4)] public uint StartGroupID;
    public override uint GetId() => unchecked((uint)(ID));
}
