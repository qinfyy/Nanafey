// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class RelicConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public RelicType Type;
    [HsrField(Order = 4)] public uint MainAffixGroup;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 9)] public uint CoinCost;
    [HsrField(Order = 8)] public uint ExpProvide;
    [HsrField(Order = 10)] public RelicMode Mode;
    [HsrField(Order = 6)] public uint MaxLevel;
    [HsrField(Order = 3)] public CombatPowerRelicRarityType Rarity;
    [HsrField(Order = 7)] public uint ExpType;
    [HsrField(Order = 5)] public uint SubAffixGroup;
    [HsrField(Order = 1)] public uint SetID;
    public override uint GetId() => unchecked((uint)(ID));
}
