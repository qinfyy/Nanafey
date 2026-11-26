// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelCrowdInfo : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public LevelCrowdMemberInfo[] MemberList = [];
    [HsrField(Order = 8)] public string CrowdLevelGraph = "";
    [HsrField(Order = 9)] public string NewMunicipalChatConfigPath = "";
    [HsrField(Order = 10)] public MunicipalChatCrowdInfo[] NewMunicipalChatCrowdInfos = [];
    [HsrField(Order = 11)] public uint InteractPerformanceID;
    [HsrField(Order = 12)] public float TriggerRudius;
    [HsrField(Order = 13)] public float InteractPerformanceTriggerRadius;
    [HsrField(Order = 14)] public System.Numerics.Vector3 CenterPos;
    [HsrField(Order = 15)] public LevelCrowdLoadPriority LoadPriority = (LevelCrowdLoadPriority)1;
}
