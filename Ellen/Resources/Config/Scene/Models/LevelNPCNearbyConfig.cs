// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelNPCNearbyConfig
{
    [HsrField(Order = 0)] public float ApproachRange;
    [HsrField(Order = 1)] public float DepartureRange;
    [HsrField(Order = 2)] public System.Numerics.Vector3 Offset = new(0.0f, 0.0f, 1.7999999523162842f);
}
