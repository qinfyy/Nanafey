// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class SpecialAvatarRelicRow : ExcelRowBase
{
    [HsrField(Order = 1)] public OKGJHHOHIIJ[] RelicIDList = [];
    [HsrField(Order = 2)] public string Comment2 = "";
    [HsrField(Order = 0)] public uint RelicPropertyType;
    public override uint GetId() => unchecked((uint)(RelicPropertyType));
}
