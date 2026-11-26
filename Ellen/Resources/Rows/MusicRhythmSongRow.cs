// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MusicRhythmSongRow : ExcelRowBase
{
    [HsrField(Order = 10)] public uint[] TrackIDList = [];
    [HsrField(Order = 7)] public string BGMMenuState = "";
    [HsrField(Order = 11)] public uint[] PresetIDList = [];
    [HsrField(Order = 8)] public string BGMStageState = "";
    [HsrField(Order = 5)] public int[] GridNumList = [];
    [HsrField(Order = 6)] public string MixingWaveMatPath = "";
    [HsrField(Order = 16)] public uint[] SoundEffectIDList = [];
    [HsrField(Order = 14)] public int PresetEndGrid;
    [HsrField(Order = 1)] public uint LimitSubMission;
    [HsrField(Order = 9)] public HsrTextId SongName;
    [HsrField(Order = 3)] public uint UnlockTypeParam;
    [HsrField(Order = 2)] public uint UnlockType;
    [HsrField(Order = 12)] public uint GridTransitionTime;
    [HsrField(Order = 15)] public uint SoundEffectUnlockSubMission;
    [HsrField(Order = 13)] public int PresetStartGrid;
    [HsrField(Order = 4)] public uint GridNum;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)(ID));
}
