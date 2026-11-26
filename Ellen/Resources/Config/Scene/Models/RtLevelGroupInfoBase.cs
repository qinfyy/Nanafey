// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class RtLevelGroupInfoBase
{
    [HsrField(Order = 0)] public string GroupName = "";
    [HsrField(Order = 1)] public GroupCategory Category;
    [HsrField(Order = 2)] public string ConfigPrefabPath = "";
    [HsrField(Order = 3)] public string LevelGraph = "";
    [HsrField(Order = 4)] public string AreaAnchorName = "";
    [HsrField(Order = 5)] public GroupSaveType SaveType = (GroupSaveType)1;
    [HsrField(Order = 6)] public LevelGroupMissionConditionSet? LoadCondition;
    [HsrField(Order = 7)] public LevelGroupMissionConditionSet? UnloadCondition;
    [HsrField(Order = 8)] public LevelGroupMissionConditionSet? ForceUnloadCondition;
    [HsrField(Order = 9)] public LevelGroupSavedValueConditionSet? SavedValueCondition;
    [HsrField(Order = 10)] public LevelGroupSystemUnlockConditionSet? SystemUnlockCondition;
    [HsrField(Order = 11)] public LevelGroupAtmosphereLoadConditionSet? AtmosphereCondition;
    [HsrField(Order = 12)] public bool UseCustomSaveData;
    [HsrField(Order = 13)] public bool IsPendedLoad;
    [HsrField(Order = 14)] public bool IsPendedUnload;
    [HsrField(Order = 15)] public LevelGroupLoadSide LoadSide;
    [HsrField(Order = 16)] public bool LoadOnInitial;
    [HsrField(Order = 17)] public uint OwnerMainMissionID;
    [HsrField(Order = 18)] public string[] AirlineInitPrefabPaths = [];
    [HsrField(Order = 19)] public LevelGroupRandomInitInfo? RandomInit;
    [HsrField(Order = 20)] public GroupState[] GroupStateList = [];
    [HsrField(Order = 21)] public Dictionary<uint, GroupPropertyConfig> GroupPropertyMap = [];
    [HsrField(Order = 22)] public uint GroupRefreshID;
    [HsrField(Order = 23)] public LevelGraphValueSource? ValueSource;
    [HsrField(Order = 24)] public uint[] ConflictIDList = [];
    [HsrField(Order = 25)] public bool IsHoyoGroup;
    [HsrField(Order = 26)] public HoYoGroupType HoYoGroupType;
    [HsrField(Order = 27)] public HoyoGroupStreamingTemplateType StreamingTemplateType = (HoyoGroupStreamingTemplateType)1;
    [HsrField(Order = 28)] public GraphicQuality HoyoGroupLowestLoadPlatformQuality = (GraphicQuality)5;
    [HsrField(Order = 29)] public uint[] ConflictWhiteList = [];
    [HsrField(Order = 30)] public bool EnableGroupAI;
    [HsrField(Order = 31)] public HoyoTagContainer? TagContainer;
    [HsrField(Order = 32)] public bool IsSaveNeedMergeBack;
    [HsrField(Order = 33)] public LevelAnchorInfo[] AnchorList = [];
    [HsrField(Order = 34)] public LevelMonsterInfo[] MonsterList = [];
    [HsrField(Order = 35)] public LevelPropInfo[] PropList = [];
    [HsrField(Order = 36)] public LevelDistrictInfo[] DistrictList = [];
    [HsrField(Order = 37)] public LevelWaypointInfo[] WaypointList = [];
    [HsrField(Order = 38)] public LevelPathwayInfo[] PathwayList = [];
    [HsrField(Order = 39)] public LevelBattleAreaInfo[] BattleAreaList = [];
    [HsrField(Order = 40)] public LevelNPCInfo[] NPCList = [];
    [HsrField(Order = 41)] public LevelCrowdInfo[] CrowdList = [];
    [HsrField(Order = 42)] public LevelPedestrianInfo[] PedestrianList = [];
    [HsrField(Order = 43)] public LevelPedestrianV2Info[] PedestrianV2List = [];
    [HsrField(Order = 44)] public LevelAudienceInfo[] AudienceList = [];
    [HsrField(Order = 45)] public LevelSmartObjectInfo[] SmartObjectList = [];
    [HsrField(Order = 46)] public LevelCurveInfo[] CurveList = [];
    [HsrField(Order = 47)] public LevelLittleGameInfo[] LittleGameList = [];
}
