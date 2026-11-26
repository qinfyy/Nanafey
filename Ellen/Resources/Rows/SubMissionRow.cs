// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class SubMissionRow : ExcelRowBase
{
    // 以下仅为原生运行时派生状态，不属于 bytes：<Inited>k__BackingField。
    [HsrField(Order = 1)] public HsrTextId TargetText;
    [HsrField(Order = 0)] public uint SubMissionID;
    [HsrField(Order = 2)] public HsrTextId DescrptionText;
    public override uint GetId() => unchecked((uint)(SubMissionID));
}
