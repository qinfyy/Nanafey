// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelSmartObjectPointInfo
{
    [HsrField(Order = 0)] public float PosX;
    [HsrField(Order = 1)] public float PosY;
    [HsrField(Order = 2)] public float PosZ;
    [HsrField(Order = 3)] public float RotY;
    [HsrField(Order = 4)] public SORestartMode RestartMode = (SORestartMode)1;
    [HsrField(Order = 5)] public SOTaskConfig? RootTask;
}
