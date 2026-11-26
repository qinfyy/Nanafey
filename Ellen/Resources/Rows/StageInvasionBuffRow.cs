// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class StageInvasionBuffRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint MazeBuffID;
    [HsrField(Order = 0)] public uint InvasionID;
    [HsrField(Order = 2)] public HsrTextId InvasionDesc;
    public override uint GetId() => unchecked((uint)(InvasionID));
}
