// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SO_PlayInteractOnPoint : SOTaskConfig
{
    [HsrField(Order = 1)] public bool ForceStartMotion;
    [HsrField(Order = 2)] public bool ForceAtPosition;
    [HsrField(Order = 3)] public bool AlignRotation;
    [HsrField(Order = 4)] public string CharacterID = "";
    [HsrField(Order = 5)] public uint MotionID;
    [HsrField(Order = 6)] public float Duration;
}
