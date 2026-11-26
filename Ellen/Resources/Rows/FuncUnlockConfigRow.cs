// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class FuncUnlockConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public ConditionParam[] Conditions = [];
    [HsrField(Order = 2)] public EntranceShowType[] ShowCondition = [];
    [HsrField(Order = 0)] public uint UnlockID;
    public override uint GetId() => unchecked((uint)(UnlockID));
}
