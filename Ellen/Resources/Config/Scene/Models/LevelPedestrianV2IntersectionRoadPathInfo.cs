// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionRoadPathInfo
{
    [HsrField(Order = 0)] public LevelPedestrianV2RoadEntryInfo? RoadEntryA;
    [HsrField(Order = 1)] public LevelPedestrianV2RoadEntryInfo? RoadEntryB;
    [HsrField(Order = 2)] public System.Numerics.Vector3[] ConnectPoints = [];
}
