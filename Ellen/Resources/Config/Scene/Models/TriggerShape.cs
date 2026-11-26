// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum TriggerShape : int
 {
    Sphere = 0,
    Box = 1,
    Capsule = 2,
    Polygon = 3,
    GeometrySphere = 4,
    GeometryBox = 5,
}
