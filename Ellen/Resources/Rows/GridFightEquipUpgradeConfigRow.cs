// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightEquipUpgradeConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint UpgradeID;
    [HsrField(Order = 0)] public uint PreID;
    public override uint GetId() => unchecked((uint)((int)PreID));
}
