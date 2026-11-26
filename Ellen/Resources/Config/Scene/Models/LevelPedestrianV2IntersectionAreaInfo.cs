// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionAreaInfo
{
    [HsrField(Order = 0)] public System.Numerics.Vector3 LimitPoint;
    [HsrField(Order = 1)] public System.Numerics.Vector3 LimitDirection;
    [HsrField(Order = 2)] public float LimitWidth;
    [HsrField(Order = 3)] public float LimitDistance;
}
