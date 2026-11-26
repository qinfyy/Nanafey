// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengeBossMazeExtraConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public uint MonsterID3;
    [HsrField(Order = 2)] public uint MonsterID2;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public uint MonsterID1;
    public override uint GetId() => unchecked((uint)(ID));
}
