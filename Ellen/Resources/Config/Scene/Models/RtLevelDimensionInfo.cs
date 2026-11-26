// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class RtLevelDimensionInfo
{
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public LevelDimensionCategory Category;
    [HsrField(Order = 2)] public string DefaultEnviroProfile = "";
    [HsrField(Order = 3)] public MapCameraType CameraType;
    [HsrField(Order = 4)] public LevelBattleAreaInfo[] BattleAreaList = [];
    [HsrField(Order = 5)] public string CameraPrefabPath = "";
    [HsrField(Order = 6)] public FloorCustomValueConfig[] ConstValues = [];
    [HsrField(Order = 7)] public FloorSavedValueConfig[] SavedValues = [];
    [HsrField(Order = 8)] public Dictionary<string, SavedValueDimensionConfig> SavedValueConfigDict = [];
    [HsrField(Order = 9)] public HoyoTagContainer? TagContainer;
    [HsrField(Order = 10)] public bool IsExclusiveSaveMapSection;
    [HsrField(Order = 11)] public bool UnlockAllMapSectionOnInitial;
    [HsrField(Order = 12)] public uint[] GroupIndexList = [];
    [HsrField(Order = 13)] public uint[] ExclusiveSavedGroupIDList = [];
    [HsrField(Order = 14)] public uint StartGroupIndex;
    [HsrField(Order = 15)] public uint StartAnchorID;
}
