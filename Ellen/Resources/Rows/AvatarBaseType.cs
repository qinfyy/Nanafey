// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public enum AvatarBaseType : int
{
    Unknown = 0,
    Warrior = 1,
    Rogue = 2,
    Mage = 3,
    Shaman = 4,
    Warlock = 5,
    Knight = 6,
    Priest = 7,
    Memory = 8,
    Elation = 9,
    _Count = 10,
}
