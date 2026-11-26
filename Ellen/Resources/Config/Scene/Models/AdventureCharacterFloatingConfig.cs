// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class AdventureCharacterFloatingConfig
{
    [HsrField(Order = 0)] public bool ForceUseWorldUp;
    [HsrField(Order = 1)] public float Height;
    [HsrField(Order = 2)] public float Offset;
    [HsrField(Order = 3)] public float LoopDuration;
    [HsrField(Order = 4)] public string CurveName = "";
}
