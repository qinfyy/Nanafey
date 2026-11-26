// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum TimeRewindView : int
 {
    None = 0,
    Normal = 1,
    Special = 2,
    Disable = 3,
    Static = 4,
    Specular = 5,
    ErrorSpecular = 6,
}
