// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum TimeRewindObjectType : int
 {
    None = 0,
    Pillar = 1,
    Bridge = 2,
    FoundationBall = 3,
    Carving = 4,
    Chandelier = 5,
    Fan = 6,
}
