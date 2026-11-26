// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightCraftConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public uint[] CostEquipList = [];
    [HsrField(Order = 0)] public uint CraftID;
    [HsrField(Order = 2)] public uint CraftEquipID;
    [HsrField(Order = 1)] public uint ID;
    public override uint GetId() => unchecked((uint)((int)CraftID));
}
