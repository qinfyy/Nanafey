// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum TalkChosenType : int
 {
    undefined = 0,
    loop = 1,
    random = 2,
}
