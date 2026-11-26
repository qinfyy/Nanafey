// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionCrosswalkInfo : LevelPedestrianV2IntersectionInfo
{
    [HsrField(Order = 7)] public string BindCityIntersectionSignName = "";
    [HsrField(Order = 8)] public LevelPedestrianV2IntersectionAreaInfo[] AreaInfo = [];
    [HsrField(Order = 9)] public LevelPedestrianV2IntersectionConnectAreaInfo[] ConnectAreaInfo = [];
}
