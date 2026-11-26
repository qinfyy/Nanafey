// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightNodeTemplateConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public uint[] ParamList = [];
    [HsrField(Order = 0)] public uint NodeTemplateID;
    [HsrField(Order = 4)] public uint IsAugment;
    [HsrField(Order = 2)] public GridFightNodeType NodeType;
    [HsrField(Order = 1)] public uint StageID;
    [HsrField(Order = 6)] public uint BasicGoldRewardNum;
    [HsrField(Order = 5)] public uint PenaltyBonusRuleID;
    public override uint GetId() => unchecked((uint)((int)NodeTemplateID));
}
