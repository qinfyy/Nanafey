// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SO_WeightedSelector : SOCompositeConfig
{
    [HsrField(Order = 5)] public uint[] Weights = [];
    [HsrField(Order = 6)] public SOTaskConfig[] Tasks = [];
}
