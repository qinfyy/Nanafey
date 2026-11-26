// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelValidNavmapSubmapConfig
{
    [HsrField(Order = 0)] public uint SubmapID;
    [HsrField(Order = 1)] public uint NearbyTeleportMappingInfoID;
    [HsrField(Order = 2)] public LevelEntityRef[] FiveDimInstances = [];
}
