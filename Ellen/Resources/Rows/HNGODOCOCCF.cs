// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class HNGODOCOCCF : ExcelRowBase
{
    [HsrField(Order = 6)] public uint[] JEBMBCLBIOI = [];
    [HsrField(Order = 3)] public uint[] LCHKKJDBLGM = [];
    [HsrField(Order = 8)] public AttackDamageType[] LOJCIDLKPKG = [];
    [HsrField(Order = 7)] public uint[] HFIAAGAKFMD = [];
    [HsrField(Order = 14)] public ItemConfig[] OGALGHMIIAH = [];
    [HsrField(Order = 13)] public ItemConfig[] EGEEJLHBALB = [];
    [HsrField(Order = 5)] public uint[] MLMEGBLDFKE = [];
    [HsrField(Order = 10)] public uint[] OGEOMCGNNMP = [];
    [HsrField(Order = 12)] public uint IMCMJHAMMKK;
    [HsrField(Order = 9)] public uint GNOOAGPBNLD;
    [HsrField(Order = 4)] public uint PHOIICMCGIH;
    [HsrField(Order = 0)] public uint PHFMCACHFIJ;
    [HsrField(Order = 2)] public uint EMNJGCPDIFF;
    [HsrField(Order = 11)] public uint GNGENMHNLAH;
    [HsrField(Order = 1)] public uint DLCKKJFMJOB;
    public override uint GetId() => unchecked((uint)PHFMCACHFIJ);
}
