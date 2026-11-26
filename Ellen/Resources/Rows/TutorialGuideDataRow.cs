// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class TutorialGuideDataRow : ExcelRowBase
{
    [HsrField(Order = 2)] public string ImagePath = "";
    [HsrField(Order = 1)] public TutorialPlatformType PlatformType;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public HsrTextId DescText;
    public override uint GetId() => unchecked((uint)(ID));
}
