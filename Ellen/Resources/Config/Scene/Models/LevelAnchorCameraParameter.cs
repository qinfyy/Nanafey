// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelAnchorCameraParameter : LevelAnchorParameter
{
    [HsrField(Order = 0)] public float fov;
    [HsrField(Order = 1)] public bool AimIsComposer;
    [HsrField(Order = 2)] public System.Numerics.Vector3 AimTrackedObjectOffset;
    [HsrField(Order = 3)] public float AimHorizontalDamping;
    [HsrField(Order = 4)] public float AimVerticalDamping;
    [HsrField(Order = 5)] public float AimScreenX;
    [HsrField(Order = 6)] public float AimScreenY;
    [HsrField(Order = 7)] public float AimDeadZoneWidth;
    [HsrField(Order = 8)] public float AimDeadZoneHeight;
}
