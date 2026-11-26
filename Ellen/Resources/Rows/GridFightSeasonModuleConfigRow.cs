// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightSeasonModuleConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint ActivityModuleID;
    [HsrField(Order = 4)] public uint OfferingID;
    [HsrField(Order = 3)] public uint MaxRewardExp;
    [HsrField(Order = 5)] public uint ActivityQuestConfigID;
    [HsrField(Order = 1)] public uint SubSeasonID;
    [HsrField(Order = 0)] public uint SeasonID;
    public override uint GetId() => unchecked((uint)SeasonID);
}
