// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RelicSubAffixConfigRow : ExcelRowBase
{
    [HsrField(Order = 5)] public uint StepNum;
    [HsrField(Order = 0)] public uint GroupID;
    [HsrField(Order = 3)] public HsrFixPoint BaseValue;
    [HsrField(Order = 4)] public HsrFixPoint StepValue;
    [HsrField(Order = 2)] public AvatarPropertyType Property;
    [HsrField(Order = 1)] public uint AffixID;
    public override uint GetId() => unchecked((uint)(GroupID * 100 + AffixID));
}
