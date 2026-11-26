// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightRoleSwitchConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] ParamList = [];
    [HsrField(Order = 3)] public uint BaseRoleID;
    [HsrField(Order = 0)] public uint RoleID;
    [HsrField(Order = 1)] public RoleSwitchCondType Condition;
    public override uint GetId() => unchecked((uint)RoleID);
}
