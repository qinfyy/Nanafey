// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum CompareType : int
 {
    Unknow = 0,
    Greater = 1,
    GreaterEqual = 2,
    NotEqual = 3,
    Equal = 4,
    LessEqual = 5,
    Less = 6,
}
