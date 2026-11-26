// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelAnchorInfo : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public float RotX;
    [HsrField(Order = 8)] public float RotZ;
    [HsrField(Order = 9)] public LevelAnchorUsage Usage;
    [HsrField(Order = 10)] public string LookAtCameraTemplate = "";
    [HsrField(Order = 11)] public LevelAnchorParameter? CustomParameter;
}
