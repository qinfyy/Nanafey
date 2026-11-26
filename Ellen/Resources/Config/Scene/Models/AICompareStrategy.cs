// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum AICompareStrategy : int
 {
    Unknow = 0,
    Min = 1,
    MinRatio = 2,
    Max = 3,
    MaxRatio = 4,
    Compare = 5,
}
