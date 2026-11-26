// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class CCDMGPLMKHJ : ExcelRowBase
{
    [HsrField(Order = 4)] public JHCAHJLOHAG[] HHBEAPOCLPC = [];
    [HsrField(Order = 0)] public UpgradeAvatarSubRelicType AMAPBCEEKFP;
    [HsrField(Order = 3)] public RelicType EMLJEDBDDDM;
    [HsrField(Order = 2)] public uint FAONKFODAHF;
    [HsrField(Order = 5)] public uint PPBBCGALMLJ;
    [HsrField(Order = 1)] public CombatPowerRelicRarityType GMNJOHLBFDA;
    public override uint GetId() => unchecked((uint)FAONKFODAHF);
}
