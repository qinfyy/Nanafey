// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightRoleRecommendEquipConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public uint[] FirstRecommendEquipList = [];
    [HsrField(Order = 3)] public uint[] SecondRecommendEquipList = [];
    [HsrField(Order = 0)] public uint RoleID;
    [HsrField(Order = 1)] public GridFightPreset FrontBackType;
    public override uint GetId() => unchecked((uint)((int)RoleID));
}
