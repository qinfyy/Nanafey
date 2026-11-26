// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MusicRhythmPhaseRow : ExcelRowBase
{
    [HsrField(Order = 5)] public string PostImgPath = "";
    [HsrField(Order = 2)] public uint[] TrackIDList = [];
    [HsrField(Order = 4)] public HsrTextId LiveName;
    [HsrField(Order = 0)] public uint Phase;
    [HsrField(Order = 3)] public uint FinishMissionID;
    [HsrField(Order = 1)] public uint SongID;
    public override uint GetId() => unchecked((uint)(Phase));
}
