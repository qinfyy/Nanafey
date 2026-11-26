// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightTraitBaseConfigRow : ExcelRowBase
{
    // 以下仅为原生运行时派生状态，不属于 bytes：TraitLayerList。
    [HsrField(Order = 8)] public uint[] TraitEffectList = [];
    [HsrField(Order = 2)] public string TraitSearchKey = "";
    [HsrField(Order = 11)] public HsrFixPoint[] BaseDescParamList = [];
    [HsrField(Order = 13)] public string LevelGraphPath = "";
    [HsrField(Order = 5)] public uint[] BEIDList = [];
    [HsrField(Order = 4)] public string MiniIconPath = "";
    [HsrField(Order = 3)] public string IconPath = "";
    [HsrField(Order = 12)] public string CutinPath = "";
    [HsrField(Order = 14)] public uint SeasonID;
    [HsrField(Order = 7)] public GridFightTraitType TraitType;
    [HsrField(Order = 15)] public uint TraitSortPriority;
    [HsrField(Order = 6)] public HsrTextId TraitName;
    [HsrField(Order = 10)] public HsrTextId TraitBaseSimpleDesc;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public GridFightActivationType ActivationType;
    [HsrField(Order = 9)] public HsrTextId TraitBaseDesc;
    public override uint GetId() => unchecked((uint)((int)ID));
}
