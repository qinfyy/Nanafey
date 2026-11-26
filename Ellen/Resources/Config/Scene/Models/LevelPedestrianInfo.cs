// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianInfo : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public LevelPedestrianMemberInfo[] Members = [];
    [HsrField(Order = 8)] public LevelPedestrianFlowInfo[] Flows = [];
    [HsrField(Order = 9)] public LevelPedestrianNodeInfo[] Path = [];
    [HsrField(Order = 10)] public LevelPedestrianLineUpPointInfo[] LineUps = [];
    [HsrField(Order = 11)] public float ForwardTrafficPerMinute;
    [HsrField(Order = 12)] public float BackwardTrafficPerMinute;
    [HsrField(Order = 13)] public NpcWalkStyleWeightInfo[] WalkStyleOverrideList = [];
}
