// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum SO_FaceToPositionType : int
 {
    AnchorPoint = 0,
    Entity = 1,
    LocalPlayer = 2,
}
