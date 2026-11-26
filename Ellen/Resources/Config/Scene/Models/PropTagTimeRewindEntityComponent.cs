// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class PropTagTimeRewindEntityComponent : PropTagComponent
{
    [HsrField(Order = 1)] public TimeRewindObjectType TimeRewindObjectType;
    [HsrField(Order = 2)] public bool EnablePersistence = true;
    [HsrField(Order = 3)] public bool EnableOverrideEraStateType;
    [HsrField(Order = 4)] public EraStateType OverrideEraStateType;
    [HsrField(Order = 5)] public bool RebuildWhenHitPlayer = true;
    [HsrField(Order = 6)] public bool IgnoreOtherTimeRewindHit;
    [HsrField(Order = 7)] public bool HitPlayerWhenRewind;
    [HsrField(Order = 8)] public bool RewindDisableCameraDamp;
    [HsrField(Order = 9)] public string InitState = "";
    [HsrField(Order = 10)] public bool OptimizeCameraLookAt;
    [HsrField(Order = 11)] public bool ResetCameraAxisWhenRewindFinish;
    [HsrField(Order = 12)] public string LookAtAttachPoint = "";
    [HsrField(Order = 13)] public string BackupLookAtAttachPoint = "";
    [HsrField(Order = 14)] public float LockRangeOverride;
    [HsrField(Order = 15)] public float MaxRewindTimeOverride;
    [HsrField(Order = 16)] public string SelectTargetAttachPoint = "";
    [HsrField(Order = 17)] public string BackupSelectTargetAttachPoint = "";
    [HsrField(Order = 18)] public TimeRewindSelectPointBlendMode SelectPointBlendType;
    [HsrField(Order = 19)] public System.Numerics.Vector3 LookAtOffsetOverride;
    [HsrField(Order = 20)] public TimeRewindEntityAnimOverride[] AnimStateOverride = [];
    [HsrField(Order = 21)] public string TimeRewindAnimEventJson = "";
    [HsrField(Order = 22)] public uint ResetPlayerAnchorID;
    [HsrField(Order = 23)] public string DetectColliderAttachPoint = "";
    [HsrField(Order = 24)] public bool UseSpecialRewindView;
    [HsrField(Order = 25)] public bool EnableReverseRewind;
    [HsrField(Order = 26)] public bool EnableLoopRewindControl;
    [HsrField(Order = 27)] public bool EnableLoopRewindSnap;
    [HsrField(Order = 28)] public float EnableLoopRewindSnapRatio = 0.8999999761581421f;
    [HsrField(Order = 29)] public bool ConstraintLoopRewindTime;
    [HsrField(Order = 30)] public BindTimeRewindMultiControlType BindSpecialControl;
    [HsrField(Order = 31)] public FoundationAndBallBind? FoundationAndBallBind;
    [HsrField(Order = 32)] public DestructibleBridgeBind? DestructibleBridgeBind;
    [HsrField(Order = 33)] public ContainerAndSeedBind? ContainerAndSeedBind;
    [HsrField(Order = 34)] public PerformanceSplitObjectBind? PerformanceSplitObjectBind;
    [HsrField(Order = 35)] public bool EnableOverrideOverlayConfig;
    [HsrField(Order = 36)] public TimeRewindMaterialOverlayConfig? OverrideOverlayConfig;
}
