// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightMonsterConfigRow : ExcelRowBase
{
    [HsrField(Order = 4)] public uint Star3EliteGroup3;
    [HsrField(Order = 1)] public uint MonsterTier;
    [HsrField(Order = 0)] public uint MonsterID;
    [HsrField(Order = 3)] public uint Star2EliteGroup3;
    [HsrField(Order = 2)] public uint Star1EliteGroup3;
    [HsrField(Order = 5)] public uint Star4EliteGroup3;
    public override uint GetId() => unchecked((uint)((int)MonsterID));
}
