// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class FoundationAndBallBind
{
    [HsrField(Order = 0)] public uint BallInstanceID;
    [HsrField(Order = 1)] public FoundationPropStateConfig[] PropStateConfigs = [];
    [HsrField(Order = 2)] public bool OverrideBallOffset;
    [HsrField(Order = 3)] public System.Numerics.Vector3 BallPositionOffset;
    [HsrField(Order = 4)] public bool OverrideFoundationAnim;
    [HsrField(Order = 5)] public string FoundationBrokenAnim = "";
}
