// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelDistrictInfo : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public float RotX;
    [HsrField(Order = 8)] public float RotZ;
    [HsrField(Order = 9)] public System.Numerics.Vector3 Scale = new(1.0f, 1.0f, 1.0f);
    [HsrField(Order = 10)] public LevelTriggerInfo? Trigger;
    [HsrField(Order = 11)] public bool LoadOnInitial = true;
    [HsrField(Order = 12)] public AudioStateConfig[] OnEnterAudioState = [];
    [HsrField(Order = 13)] public AudioStateConfig[] OnExitAudioState = [];
    [HsrField(Order = 14)] public DistrictAudioRTPCConfig[] OnEnterRTPC = [];
    [HsrField(Order = 15)] public DistrictAudioRTPCConfig[] OnExitRTPC = [];
    [HsrField(Order = 16)] public DistrictAreaSoundConfig? OnEnterAreaSound;
    [HsrField(Order = 17)] public DistrictAreaSoundConfig? TransitionSound;
    [HsrField(Order = 18)] public DistrictSoundUsage SoundUsage;
    [HsrField(Order = 19)] public DistrictType DistrictType;
    [HsrField(Order = 20)] public bool CanTriggerByFakeAvatar;
    [HsrField(Order = 21)] public string RoomAuxBus = "";
    [HsrField(Order = 22)] public string BGMEmotion = "";
    [HsrField(Order = 23)] public bool InRoomEmitter;
    [HsrField(Order = 24)] public float NPCCrowdRadius = 25.0f;
    [HsrField(Order = 25)] public string LevelGraph = "";
    [HsrField(Order = 26)] public LevelGraphValueSource? ValueSource;
}
