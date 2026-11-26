// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightTraitLayerConfigRow : ExcelRowBase
{
    [HsrField(Order = 9)] public HsrFixPoint[] PropertyParamList = [];
    [HsrField(Order = 7)] public AvatarPropertyValue[] OverrideBEPropertyList = [];
    [HsrField(Order = 5)] public AvatarPropertyValue[] TraitMemberPropertyList = [];
    [HsrField(Order = 6)] public AvatarPropertyValue[] AllMemberPropertyList = [];
    [HsrField(Order = 8)] public HsrTextId PropertyDesc;
    [HsrField(Order = 4)] public GridFightPropertyBindType PropertyBindType;
    [HsrField(Order = 2)] public uint MazebuffID;
    [HsrField(Order = 0)] public uint TraitID;
    [HsrField(Order = 1)] public uint Layer;
    [HsrField(Order = 3)] public GridFightTrailLayerQuality Quality;
    public override uint GetId() => unchecked((uint)((int)TraitID));
}
