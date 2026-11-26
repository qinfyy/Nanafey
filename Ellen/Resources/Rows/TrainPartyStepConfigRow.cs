// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class TrainPartyStepConfigRow : ExcelRowBase
{
    [HsrField(Order = 8)] public string ImgPath = "";
    [HsrField(Order = 4)] public uint[] StaticPropIDList = [];
    [HsrField(Order = 7)] public HsrTextId Name;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public uint SortID;
    [HsrField(Order = 6)] public bool HasCutScene;
    [HsrField(Order = 5)] public bool HasPreview;
    [HsrField(Order = 2)] public uint CoinCost;
    [HsrField(Order = 1)] public uint GroupID;
    public override uint GetId() => unchecked((uint)(ID));
}
