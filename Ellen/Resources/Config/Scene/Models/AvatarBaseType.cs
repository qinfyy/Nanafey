// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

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
