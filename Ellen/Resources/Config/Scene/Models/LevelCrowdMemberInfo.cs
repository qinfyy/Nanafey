// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelCrowdMemberInfo
{
    [HsrField(Order = 0)] public string Identity = "";
    [HsrField(Order = 1)] public string FeatureID = "";
    [HsrField(Order = 2)] public string AssemNPCID = "";
    [HsrField(Order = 3)] public string DefaultState = "";
    [HsrField(Order = 4)] public string UniqueName = "";
    [HsrField(Order = 5)] public ECrowdLookAtMode LookAtMode = (ECrowdLookAtMode)1;
    [HsrField(Order = 6)] public string LookAtTarget = "";
    [HsrField(Order = 7)] public LevelLookAtAnchorInfo? LookAtAnchor;
    [HsrField(Order = 8)] public LevelLookAtPositionInfo? LookAtPosition;
    [HsrField(Order = 9)] public System.Numerics.Vector3 LocalPosition;
    [HsrField(Order = 10)] public float LocalRotationX;
    [HsrField(Order = 11)] public float LocalRotationY;
    [HsrField(Order = 12)] public float LocalRotationZ;
    [HsrField(Order = 13)] public LevelNPCPossessionInfo? PossessionConfig;
    [HsrField(Order = 14)] public LevelNPCPossessionInfo[] AdditivePossessionInfos = [];
    [HsrField(Order = 15)] public LevelNPCUseAnimationType DefaultAnimationType;
    [HsrField(Order = 16)] public uint DefaultIdleFreeStyleMotionID;
    [HsrField(Order = 17)] public string DefaultFreeStyleGraph = "";
    [HsrField(Order = 18)] public bool EnableExtendLayerFreeStyle;
    [HsrField(Order = 19)] public string ExtendLayerFreeStyleLayerName = "";
    [HsrField(Order = 20)] public uint ExtendLayerFreeStyleMotionID;
}
