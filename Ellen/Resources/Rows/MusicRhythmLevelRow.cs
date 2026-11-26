// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MusicRhythmLevelRow : ExcelRowBase
{
    [HsrField(Order = 6)] public uint[] InputScore = [];
    [HsrField(Order = 4)] public uint[] StarRewardIDList = [];
    [HsrField(Order = 3)] public uint[] StarScoreList = [];
    [HsrField(Order = 7)] public uint FeverComboCount;
    [HsrField(Order = 5)] public uint EnterType;
    [HsrField(Order = 8)] public uint EnterTypeParam;
    [HsrField(Order = 2)] public uint Difficulty;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public uint Group;
    [HsrField(Order = 9)] public uint LevelSecCount;
    public override uint GetId() => unchecked((uint)(ID));
}
