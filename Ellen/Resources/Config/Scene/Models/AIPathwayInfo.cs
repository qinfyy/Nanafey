// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class AIPathwayInfo
{
    [HsrField(Order = 0)] public bool UseOwnerGroup;
    [HsrField(Order = 1)] public uint UseGroup;
    [HsrField(Order = 2)] public uint UseID;
    [HsrField(Order = 3)] public PatrolType Type;
    [HsrField(Order = 4)] public uint StartAt;
}
