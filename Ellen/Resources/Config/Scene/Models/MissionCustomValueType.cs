// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum MissionCustomValueType : int
 {
    MissionResult = 0,
    LoadGroup = 1,
    Former = 2,
    ClientOnly = 3,
}
