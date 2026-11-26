// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightTraitEffectIdConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public string TraitEffectJson = "";
    [HsrField(Order = 4)] public string TraitEffectIconPath = "";
    [HsrField(Order = 2)] public HsrTextId TraitEffectDesc;
    [HsrField(Order = 1)] public GridFightTraitEffectType TraitEffectType;
    [HsrField(Order = 0)] public uint ID;
    public override uint GetId() => unchecked((uint)((int)ID));
}
