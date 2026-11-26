// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SO_Sequence : SOCompositeConfig
{
    [HsrField(Order = 5)] public bool IsLoop;
    [HsrField(Order = 6)] public bool IsShuffle;
    [HsrField(Order = 7)] public SOTaskConfig[] Tasks = [];
}
