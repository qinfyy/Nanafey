// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MappingInfoRow : ExcelRowBase
{
    [HsrField(Order = 8)] public uint[] ShowMonsterList = [];
    [HsrField(Order = 9)] public ItemConfig[] DisplayItemList = [];
    [HsrField(Order = 1)] public uint WorldLevel;
    [HsrField(Order = 7)] public HsrTextId Desc;
    [HsrField(Order = 5)] public bool IsShowMonsterSummon;
    [HsrField(Order = 4)] public bool IsShowInFog;
    [HsrField(Order = 10)] public bool isShowCleared;
    [HsrField(Order = 2)] public MappingInfoType Type;
    [HsrField(Order = 3)] public FarmTypeConfig FarmType;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 6)] public HsrTextId Name;
    public override uint GetId() => unchecked((uint)(ID * 10 + WorldLevel));
}
