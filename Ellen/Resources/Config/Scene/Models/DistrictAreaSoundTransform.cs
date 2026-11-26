// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class DistrictAreaSoundTransform
{
    [HsrField(Order = 0)] public System.Numerics.Vector3 Position;
    [HsrField(Order = 1)] public System.Numerics.Vector3 Forward;
    [HsrField(Order = 2)] public System.Numerics.Vector3 Up;
}
