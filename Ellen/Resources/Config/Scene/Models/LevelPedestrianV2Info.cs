// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2Info : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public string MemberConfigPath = "";
    [HsrField(Order = 8)] public string ExtendFreeStyleConfigPath = "";
    [HsrField(Order = 9)] public LevelPedestrianV2EmitInfo[] Emitters = [];
    [HsrField(Order = 10)] public LevelPedestrianV2RoadMapInfo? RoadMap;
    [HsrField(Order = 11)] public bool IsPosePermanent;
}
