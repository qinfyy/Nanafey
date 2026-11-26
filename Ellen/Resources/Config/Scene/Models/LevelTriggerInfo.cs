// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelTriggerInfo
{
    [HsrField(Order = 0)] public TriggerShape Shape;
    [HsrField(Order = 1)] public float Radius;
    [HsrField(Order = 2)] public float DimX;
    [HsrField(Order = 3)] public float DimY;
    [HsrField(Order = 4)] public float DimZ;
    [HsrField(Order = 5)] public System.Numerics.Vector3 Offset;
    [HsrField(Order = 6)] public System.Numerics.Vector2[] PointList = [];
    [HsrField(Order = 7)] public bool Server;
}
