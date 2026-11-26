// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPedestrianV2IntersectionChenLingTribeInfo : LevelPedestrianV2IntersectionInfo
{
    [HsrField(Order = 7)] public uint MaxMemberCount = 15U;
    [HsrField(Order = 8)] public uint MemberEmitSpeed = 120U;
    [HsrField(Order = 9)] public float SlotRadius = 0.25f;
    [HsrField(Order = 10)] public LevelPedestrianV2RoadEntryInfo[] EnterRoadEntries = [];
    [HsrField(Order = 11)] public LevelPedestrianV2RoadEntryInfo[] ExitRoadEntries = [];
    [HsrField(Order = 12)] public float OverrideExitTriggerRadius = -1.0f;
    [HsrField(Order = 13)] public string ExitTriggerAnim = "";
    [HsrField(Order = 14)] public float ExitSpeedRatio = 2.5f;
    [HsrField(Order = 15)] public System.Numerics.Vector2 RandomAutoLeaveRange = new(10.0f, 60.0f);
    [HsrField(Order = 16)] public bool AllowMemberActivity = true;
    [HsrField(Order = 17)] public float DropPercent;
    [HsrField(Order = 18)] public LevelPedestrianV2IntersectionChenLingTribeDropPointInfo[] DropPoints = [];
    [HsrField(Order = 19)] public string ChenLingStackGroupCollectionConfigPath = "";
    [HsrField(Order = 20)] public string[] ChenLingStackGroupUniqueNames = [];
    [HsrField(Order = 21)] public float ChenLingStackGroupWeight;
}
