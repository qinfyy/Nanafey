// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum HoyoTagEvalType : int
 {
    HasAll = 0,
    HasAny = 1,
    HasAllExact = 2,
    HasAnyExact = 3,
    NotHasAll = 4,
    NotHasAny = 5,
    NotHasAllExact = 6,
    NotHasAnyExact = 7,
}
