// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class SO_KeepDistanceMoveTo : SOTaskConfig
{
    [HsrField(Order = 1)] public SO_PositionType PositionType;
    [HsrField(Order = 2)] public CharacterMotionFlag MoveStance = (CharacterMotionFlag)2;
    [HsrField(Order = 3)] public float StartRunDistance;
    [HsrField(Order = 4)] public float StartSprintDistance;
    [HsrField(Order = 5)] public float FreeScaleDistance;
    [HsrField(Order = 6)] public float ScaleInterval = 0.25f;
    [HsrField(Order = 7)] public float TransitionTime = 0.25f;
    [HsrField(Order = 8)] public float PlayerSpeedRatio = 1.2000000476837158f;
    [HsrField(Order = 9)] public float ScaleStep = 0.20000000298023224f;
}
