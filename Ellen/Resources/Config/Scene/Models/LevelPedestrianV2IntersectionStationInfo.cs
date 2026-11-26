// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionStationInfo : LevelPedestrianV2IntersectionInfo
{
    [HsrField(Order = 7)] public uint MaxMemberCount = 5U;
    [HsrField(Order = 8)] public uint MaxSpawnMemberCount = 2U;
    [HsrField(Order = 9)] public string BindStationName = "";
    [HsrField(Order = 10)] public LevelPedestrianV2IntersectionAreaInfo[] AreaInfo = [];
    [HsrField(Order = 11)] public LevelPedestrianV2IntersectionConnectAreaInfo[] ConnectAreaInfo = [];
}
