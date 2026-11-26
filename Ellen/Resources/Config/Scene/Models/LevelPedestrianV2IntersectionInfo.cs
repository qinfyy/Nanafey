// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionInfo
{
    [HsrField(Order = 0)] public System.Numerics.Vector3 Origin;
    [HsrField(Order = 1)] public System.Numerics.Vector3 Rotation;
    [HsrField(Order = 2)] public float Radius;
    [HsrField(Order = 3)] public LevelPedestrianV2RoadEntryInfo[] RoadEntries = [];
    [HsrField(Order = 4)] public LevelPedestrianV2RoadEntryConnectInfo[] RoadConnects = [];
    [HsrField(Order = 5)] public LevelPedestrianV2RoadEntryPairInfo[] ForbidRoadEntries = [];
    [HsrField(Order = 6)] public LevelPedestrianV2IntersectionRoadPathInfo[] RoadPathInfo = [];
}
