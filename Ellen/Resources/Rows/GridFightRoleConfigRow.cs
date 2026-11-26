// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightRoleConfigRow : ExcelRowBase
{
    [HsrField(Order = 10)] public uint[] BackendRankList = [];
    [HsrField(Order = 5)] public GridFightChargeType[] ChargeType = [];
    [HsrField(Order = 6)] public string MaxSPIcon = "";
    [HsrField(Order = 7)] public uint[] TraitList = [];
    [HsrField(Order = 4)] public GridFightRoleSkillTag HealOrShieldDisplay;
    [HsrField(Order = 3)] public uint Rarity;
    [HsrField(Order = 13)] public uint SeasonID;
    [HsrField(Order = 12)] public uint SpecialAvatarID;
    [HsrField(Order = 2)] public GridFightPreset FrontBackType;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 11)] public uint EquipmentID;
    [HsrField(Order = 8)] public bool IsInPool;
    [HsrField(Order = 9)] public bool IsInBook;
    [HsrField(Order = 15)] public uint IsFakeAvatar;
    [HsrField(Order = 14)] public uint IsExpert;
    [HsrField(Order = 1)] public uint AvatarID;
    public override uint GetId() => unchecked((uint)((int)ID));
}
