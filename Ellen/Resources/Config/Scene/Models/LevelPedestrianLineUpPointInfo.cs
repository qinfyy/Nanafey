// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianLineUpPointInfo
{
    [HsrField(Order = 0)] public LevelPedestrianLineUpSourceInfo[] Sources = [];
    [HsrField(Order = 1)] public string LineUpPointName = "";
    [HsrField(Order = 2)] public System.Numerics.Vector3 LocalPosition;
    [HsrField(Order = 3)] public float LocalRotationY;
    [HsrField(Order = 4)] public uint MaxMember = 5U;
    [HsrField(Order = 5)] public float LineUpLength = 5.0f;
    [HsrField(Order = 6)] public float LineUpRange = 5.0f;
    [HsrField(Order = 7)] public float GetInOffset;
}
