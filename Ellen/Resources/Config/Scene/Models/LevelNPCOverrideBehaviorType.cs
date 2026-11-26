// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum LevelNPCOverrideBehaviorType : int
 {
    None = 0,
    TrainPassenger = 1,
    TrainVisitor = 2,
    DreamlandActor = 3,
    RuanMadeCake = 4,
}
