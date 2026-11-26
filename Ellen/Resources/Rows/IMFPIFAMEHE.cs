// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class IMFPIFAMEHE : ExcelRowBase
{
    [HsrField(Order = 7)] public string ACJDHMPPCCI = "";
    [HsrField(Order = 3)] public string EGBGCKNLHDH = "";
    [HsrField(Order = 4)] public float[] KHDOMCOJDMI = [];
    [HsrField(Order = 5)] public float[] KBHANONLIKP = [];
    [HsrField(Order = 6)] public string OLJDOBFJLOM = "";
    [HsrField(Order = 2)] public uint FNBGMDDOHEA;
    [HsrField(Order = 0)] public uint PBLDLDIEFNC;
    [HsrField(Order = 1)] public uint HHDHIDNHCBI;
    public override uint GetId() => unchecked((uint)PBLDLDIEFNC);
}
