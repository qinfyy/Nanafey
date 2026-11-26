// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightModuleBanRoleConfigRow : ExcelRowBase
{
    [HsrField(Order = 1)] public uint ModuleId;
    [HsrField(Order = 0)] public uint RoleId;
    public override uint GetId() => unchecked((uint)RoleId);
}
