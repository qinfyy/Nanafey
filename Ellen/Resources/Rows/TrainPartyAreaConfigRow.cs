// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class TrainPartyAreaConfigRow : ExcelRowBase
{
    [HsrField(Order = 7)] public string[] ShowBlockList = [];
    [HsrField(Order = 5)] public string IconPath = "";
    [HsrField(Order = 6)] public string[] HiddenBlockList = [];
    [HsrField(Order = 4)] public ProgressBonus[] ProgressBonusList = [];
    [HsrField(Order = 9)] public bool IsShowInActivity;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public uint RequireAreaID;
    [HsrField(Order = 2)] public uint Sort;
    [HsrField(Order = 1)] public HsrTextId Name;
    [HsrField(Order = 8)] public uint FirstStep;
    public override uint GetId() => unchecked((uint)(ID));
}
