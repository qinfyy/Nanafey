// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightForgeConfigRow : ExcelRowBase
{
    [HsrField(Order = 5)] public uint[] ParamList = [];
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 2)] public uint EquipNum;
    [HsrField(Order = 6)] public HsrTextId ForgeTypeDesc;
    [HsrField(Order = 4)] public GridFightForgeFuncType FuncType;
    [HsrField(Order = 1)] public GridFightEquipCategory EquipCategory;
    [HsrField(Order = 3)] public HsrTextId ForgeDesc;
    public override uint GetId() => unchecked((uint)((int)ID));
}
