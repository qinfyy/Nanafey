// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelBattleAreaInfo : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public string EnviroProfile = "";
    [HsrField(Order = 8)] public string[] Tags = [];
    [HsrField(Order = 9)] public HoyoTagContainer? TagContainer;
    [HsrField(Order = 10)] public string AnchorPrefabPath = "";
    [HsrField(Order = 11)] public string[] AudioEnterEvent = [];
    [HsrField(Order = 12)] public AudioStateConfig[] AudioState = [];
    [HsrField(Order = 13)] public DistrictAudioRTPCConfig[] AudioRTPC = [];
    [HsrField(Order = 14)] public uint PropsGroupID;
    [HsrField(Order = 15)] public uint[] AudienceGroupIDList = [];
    [HsrField(Order = 16)] public uint[] PrefetchMainMissionList = [];
    [HsrField(Order = 17)] public uint[] PrefetchSubMissionList = [];
    [HsrField(Order = 18)] public string OverrideBGMLow = "";
    [HsrField(Order = 19)] public string OverrideBGMHigh = "";
    [HsrField(Order = 20)] public uint UnifiedBattleAreaID;
    [HsrField(Order = 21)] public bool IsOverrideUnifiedConfigAudio;
}
