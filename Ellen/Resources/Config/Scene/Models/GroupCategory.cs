// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum GroupCategory : int
 {
    Normal = 0,
    Mission = 1,
    BattleProps = 2,
    BattleAudiences = 3,
    Custom = 4,
    System = 5,
    Atmosphere = 6,
}
