// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class PropSmellPathComponent : PropTagComponent
{
    [HsrField(Order = 1)] public System.Numerics.Vector3[] GraphNodes = [];
    [HsrField(Order = 2)] public SmellPathEdge[] GraphEdges = [];
    [HsrField(Order = 3)] public string SmellCurvePrefabPath = "";
    [HsrField(Order = 4)] public string CornerSmellCurvePrefabPath = "";
    [HsrField(Order = 5)] public System.Numerics.Vector3 SmellPathEndPos;
    [HsrField(Order = 6)] public float SmellControlNodeMaxAngle = 135.0f;
    [HsrField(Order = 7)] public float StartSmellLength = 8.0f;
    [HsrField(Order = 8)] public float EndSmellLength = 8.0f;
    [HsrField(Order = 9)] public float SmellGenLength = 10.0f;
    [HsrField(Order = 10)] public float SmellGenGap = 5.0f;
    [HsrField(Order = 11)] public float ControlNodeGenLengthRate = 0.6000000238418579f;
    [HsrField(Order = 12)] public float AssistantNodeSmellGenGap = 3.0f;
    [HsrField(Order = 13)] public System.Numerics.Vector3 SmellControlPointNoise;
    [HsrField(Order = 14)] public float T = 0.5f;
}
