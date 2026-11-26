// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class EffectConfig
{
    [HsrField(Order = 0)] public string EffectPath = "";
    [HsrField(Order = 1)] public bool IsAttachToTargetEntity;
    [HsrField(Order = 2)] public string AttachPoint = "";
    [HsrField(Order = 3)] public System.Numerics.Vector3 PositionOffset;
    [HsrField(Order = 4)] public System.Numerics.Vector3 RotationOffset;
    [HsrField(Order = 5)] public System.Numerics.Vector3 Scale = new(-1.0f, -1.0f, -1.0f);
    [HsrField(Order = 6)] public EffectScaleAdaptType ScaleAdaptType;
    [HsrField(Order = 7)] public bool SyncPropState;
    [HsrField(Order = 8)] public DynamicString? InitEffectState;
    [HsrField(Order = 9)] public bool ForbidLod;
    [HsrField(Order = 10)] public bool ForceSimulateImmediately = true;
}
