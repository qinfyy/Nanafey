// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class TrainPartyAreaGoalConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] StepGroupList = [];
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public uint AreaID;
    public override uint GetId() => unchecked((uint)(ID));
}
