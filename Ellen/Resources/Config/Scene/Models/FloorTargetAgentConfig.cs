// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class FloorTargetAgentConfig : FloorCustomValueConfig
{
    [HsrField(Order = 2)] public FloorInstanceType AgentType;
    [HsrField(Order = 3)] public uint GroupID;
    [HsrField(Order = 4)] public uint InstanceID;
}
