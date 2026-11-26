// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SOCompositeConfig : SOTaskConfig
{
    [HsrField(Order = 1)] public string[] WaitMessages = [];
    [HsrField(Order = 2)] public bool CompleteAfterMessage;
    [HsrField(Order = 3)] public bool DisableLookAt;
    [HsrField(Order = 4)] public bool EnableTalk;
}
