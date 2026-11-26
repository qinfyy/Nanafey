// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarPromotionRow : ExcelRowBase
{
    [HsrField(Order = 2)] public ItemConfig[] PromotionCostList = [];
    [HsrField(Order = 5)] public uint PlayerLevelRequire;
    [HsrField(Order = 8)] public HsrFixPoint DefenceBase;
    [HsrField(Order = 10)] public HsrFixPoint HPBase;
    [HsrField(Order = 4)] public uint WorldLevelRequire;
    [HsrField(Order = 0)] public uint AvatarID;
    [HsrField(Order = 15)] public HsrFixPoint RankAttackAdd;
    [HsrField(Order = 19)] public HsrFixPoint RankHPAdd;
    [HsrField(Order = 27)] public HsrFixPoint BaseAggro;
    [HsrField(Order = 22)] public HsrFixPoint CriticalChance;
    [HsrField(Order = 14)] public HsrFixPoint RankAttackBase;
    [HsrField(Order = 18)] public HsrFixPoint RankHPBase;
    [HsrField(Order = 3)] public uint MaxLevel;
    [HsrField(Order = 1)] public uint Promotion;
    [HsrField(Order = 11)] public HsrFixPoint HPAdd;
    [HsrField(Order = 24)] public HsrFixPoint RankCriticalChance;
    [HsrField(Order = 25)] public HsrFixPoint RankCriticalDamage;
    [HsrField(Order = 17)] public HsrFixPoint RankDefenceAdd;
    [HsrField(Order = 12)] public HsrFixPoint SpeedBase;
    [HsrField(Order = 7)] public HsrFixPoint AttackAdd;
    [HsrField(Order = 6)] public HsrFixPoint AttackBase;
    [HsrField(Order = 16)] public HsrFixPoint RankDefenceBase;
    [HsrField(Order = 20)] public HsrFixPoint RankSpeedBase;
    [HsrField(Order = 26)] public HsrFixPoint MinimumFatigueRatio;
    [HsrField(Order = 21)] public HsrFixPoint RankSpeedAdd;
    [HsrField(Order = 9)] public HsrFixPoint DefenceAdd;
    [HsrField(Order = 13)] public HsrFixPoint SpeedAdd;
    [HsrField(Order = 23)] public HsrFixPoint CriticalDamage;
    public override uint GetId() => unchecked((uint)(AvatarID * 10 + Promotion));
}
