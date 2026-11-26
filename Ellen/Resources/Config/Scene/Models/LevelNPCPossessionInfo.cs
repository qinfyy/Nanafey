// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelNPCPossessionInfo
{
    [HsrField(Order = 0)] public string Name = "";
    [HsrField(Order = 1)] public bool IsOverride;
    [HsrField(Order = 2)] public System.Numerics.Vector3 LocalPosition;
    [HsrField(Order = 3)] public System.Numerics.Vector3 LocalRotation;
    [HsrField(Order = 4)] public System.Numerics.Vector3 LocalScale = new(1.0f, 1.0f, 1.0f);
    [HsrField(Order = 5)] public string AttachPoint = "";
}
