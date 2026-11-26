// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum AITargetSelectorType : int
 {
    DefaultSelector = 0,
    OneDamageSelector = 1,
    SpreadDamageSelector = 2,
    AllDamageSelector = 3,
    OneHealSelector = 4,
    SpreadHealSelector = 5,
    AllHealSelector = 6,
    OneBuffSelector = 7,
    SpreadBuffSelector = 8,
    AllBuffSelector = 9,
    OneDebuffSelector = 10,
    SpreadDebuffSelector = 11,
    AllDebuffSelector = 12,
    OneControlSelector = 13,
    SpreadControlSelector = 14,
    AllControlSelector = 15,
}
