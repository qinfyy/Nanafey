// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LittleGameSandboxProfileRef
{
    [HsrField(Order = 0)] public bool Enabled;
    [HsrField(Order = 1)] public bool UseGlobalProfile;
    [HsrField(Order = 2)] public string ProfileName = "";
}
