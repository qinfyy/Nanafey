// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianFlowInfo
{
    [HsrField(Order = 0)] public uint StartNodeIndex;
    [HsrField(Order = 1)] public uint EndPedestrianGroupID;
    [HsrField(Order = 2)] public uint EndPedestrianID;
    [HsrField(Order = 3)] public uint EndNodeIndex;
    [HsrField(Order = 4)] public bool StartForward;
    [HsrField(Order = 5)] public bool EndForward;
    [HsrField(Order = 6)] public float Weight;
}
