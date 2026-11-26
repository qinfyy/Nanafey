// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class EntitySpawnConfig
{
    [HsrField(Order = 0)] public bool NeedBlackIn = true;
    [HsrField(Order = 1)] public float BlackInDistance = 25.0f;
    [HsrField(Order = 2)] public bool NeedFadeIn = true;
    [HsrField(Order = 3)] public bool NeedFadeOut = true;
}
