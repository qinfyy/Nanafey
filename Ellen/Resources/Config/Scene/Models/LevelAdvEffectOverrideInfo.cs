// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelAdvEffectOverrideInfo
{
    [HsrField(Order = 0)] public bool IsOverrideEffectPath;
    [HsrField(Order = 1)] public string EffectPath = "";
    [HsrField(Order = 2)] public bool IsOverrideFollowTargetAlways;
    [HsrField(Order = 3)] public bool FollowTargetAlways;
    [HsrField(Order = 4)] public bool IsOverrideAttachPoint;
    [HsrField(Order = 5)] public string AttachPoint = "";
    [HsrField(Order = 6)] public bool IsOverridePositionOffset;
    [HsrField(Order = 7)] public System.Numerics.Vector3 PositionOffset;
    [HsrField(Order = 8)] public bool IsOverrideRotationOffset;
    [HsrField(Order = 9)] public System.Numerics.Vector3 RotationOffset;
    [HsrField(Order = 10)] public bool IsOverrideScale;
    [HsrField(Order = 11)] public System.Numerics.Vector3 Scale = new(-1.0f, -1.0f, -1.0f);
    [HsrField(Order = 12)] public bool IsOverrideSyncTargetAnimatorParam;
    [HsrField(Order = 13)] public bool SyncTargetAnimatorParam;
}
