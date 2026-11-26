// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum BindTimeRewindMultiControlType : int
 {
    None = 0,
    FoundationAndBall = 1,
    DestructibleBridge = 2,
    ContainerAndSeed = 3,
    PerformanceSplitObject = 4,
}
