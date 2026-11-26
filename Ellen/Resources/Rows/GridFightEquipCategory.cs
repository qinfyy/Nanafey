// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum GridFightEquipCategory : int
{
    None = 0,
    Basic = 1,
    Craftable = 2,
    Emblem = 3,
    Crown = 4,
    TraitSpecial = 5,
    Artifacts = 6,
    Radiant = 7,
    Support = 8,
    Other = 9,
    Material = 10,
    Trash = 11,
    GoldTrash = 12,
    Hack = 13,
    FateEquip = 14,
    Intrinsic = 15,
    SpotLightEquip = 16,
    Food = 17,
    Trailblaze = 18,
}
