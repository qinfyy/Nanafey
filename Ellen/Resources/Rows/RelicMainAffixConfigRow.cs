// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RelicMainAffixConfigRow : ExcelRowBase
{
    [HsrField(Order = 4)] public HsrFixPoint LevelAdd;
    [HsrField(Order = 0)] public uint GroupID;
    [HsrField(Order = 1)] public uint AffixID;
    [HsrField(Order = 2)] public AvatarPropertyType Property;
    [HsrField(Order = 3)] public HsrFixPoint BaseValue;
    public override uint GetId() => unchecked((uint)(GroupID * 100 + AffixID));
}
