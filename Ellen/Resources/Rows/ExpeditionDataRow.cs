// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ExpeditionDataRow : ExcelRowBase
{
    [HsrField(Order = 10)] public AvatarBaseType[] BonusBaseTypeList = [];
    [HsrField(Order = 9)] public AttackDamageType[] BonusDamageTypeList = [];
    [HsrField(Order = 2)] public uint[] AssignerIDList = [];
    [HsrField(Order = 7)] public ItemConfig[] DisplayItemList = [];
    [HsrField(Order = 5)] public uint AvatarNumMin;
    [HsrField(Order = 1)] public HsrTextId Name;
    [HsrField(Order = 3)] public HsrTextId AssignDesc;
    [HsrField(Order = 0)] public uint ExpeditionID;
    [HsrField(Order = 4)] public uint GroupID;
    [HsrField(Order = 6)] public uint AvatarNumMax;
    [HsrField(Order = 8)] public uint UnlockMission;
    public override uint GetId() => unchecked((uint)(ExpeditionID));
}
