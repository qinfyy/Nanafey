// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class EquipmentPromotionRow : ExcelRowBase
{
    [HsrField(Order = 2)] public ItemConfig[] PromotionCostList = [];
    [HsrField(Order = 5)] public uint MaxLevel;
    [HsrField(Order = 3)] public uint WorldLevelRequire;
    [HsrField(Order = 1)] public uint Promotion;
    [HsrField(Order = 0)] public uint EquipmentID;
    [HsrField(Order = 7)] public HsrFixPoint BaseHPAdd;
    [HsrField(Order = 4)] public uint PlayerLevelRequire;
    [HsrField(Order = 8)] public HsrFixPoint BaseAttack;
    [HsrField(Order = 6)] public HsrFixPoint BaseHP;
    [HsrField(Order = 9)] public HsrFixPoint BaseAttackAdd;
    [HsrField(Order = 10)] public HsrFixPoint BaseDefence;
    [HsrField(Order = 11)] public HsrFixPoint BaseDefenceAdd;
    public override uint GetId() => unchecked((uint)(EquipmentID * 10 + Promotion));
}
