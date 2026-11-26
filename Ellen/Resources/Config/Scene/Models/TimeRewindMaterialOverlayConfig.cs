// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class TimeRewindMaterialOverlayConfig
{
    [HsrField(Order = 0)] public TimeRewindView[] ExcludeView = [];
    [HsrField(Order = 1)] public TimeRewindOverlayMaterials[] Paths = [];
}
