// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class AIConfigInfo
{
    [HsrField(Order = 0)] public string AIFile = "";
    [HsrField(Order = 1)] public bool OverrideVariable;
    [HsrField(Order = 2)] public AIPathwayInfo[] PathwayList = [];
    [HsrField(Order = 3)] public uint DefaultAIPathwayIndex;
    [HsrField(Order = 4)] public AISlaveConfig[] SlaveConfigList = [];
    [HsrField(Order = 5)] public bool EnableVision = true;
}
