// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightAugmentMonsterConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public GridFightAugmentQuality Quality;
    [HsrField(Order = 0)] public uint DivisionLevel;
    [HsrField(Order = 2)] public uint EnemyDiffLvAdd;
    public override uint GetId() => unchecked((uint)((int)DivisionLevel));
}
