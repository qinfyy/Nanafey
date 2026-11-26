// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionChenLingFactoryInfo : LevelPedestrianV2IntersectionInfo
{
    [HsrField(Order = 7)] public LevelPedestrianV2IntersectionChenLingFactoryStateInfo? SwitchState;
    [HsrField(Order = 8)] public System.Numerics.Vector3 SwitchAnchor;
    [HsrField(Order = 9)] public float SwitchAnchorRadius = 2.0f;
    [HsrField(Order = 10)] public LevelPedestrianV2IntersectionChenLingFactorySpawnInfo? SpawnInfo;
}
