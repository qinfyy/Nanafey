// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SO_PlayFreeStyle : SOTaskConfig
{
    [HsrField(Order = 1)] public string StoryAvatarID = "";
    [HsrField(Order = 2)] public uint StoryMotionID;
    [HsrField(Order = 3)] public bool ForceStart = true;
    [HsrField(Order = 4)] public float NormalizedTimeWait;
    [HsrField(Order = 5)] public float NormalizedTimeStart;
    [HsrField(Order = 6)] public float NormalizedTransitionDuration = 0.05000000074505806f;
}
