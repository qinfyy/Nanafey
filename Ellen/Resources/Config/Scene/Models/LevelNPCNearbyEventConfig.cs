// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelNPCNearbyEventConfig : LevelNPCNearbyConfig
{
    [HsrField(Order = 3)] public string ApproachEventName = "";
    [HsrField(Order = 4)] public string DepartureEventName = "";
}
