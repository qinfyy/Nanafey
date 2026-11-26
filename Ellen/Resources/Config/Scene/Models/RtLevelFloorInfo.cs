// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class RtLevelFloorInfo
{
    [HsrField(Order = 0)] public uint FloorID;
    [HsrField(Order = 1)] public uint StartGroupIndex;
    [HsrField(Order = 2)] public uint StartAnchorID;
    [HsrField(Order = 3)] public string StageData = "";
    [HsrField(Order = 4)] public MapCameraType CameraType;
    [HsrField(Order = 5)] public int[] LayerToAreaMask = [];
    [HsrField(Order = 6)] public LevelFeatureType[] LevelFeatureModules = [];
    [HsrField(Order = 7)] public string NavmapConfigPath = "";
    [HsrField(Order = 8)] public string RegionConfigPath = "";
    [HsrField(Order = 9)] public FloorCustomValueConfig[] CustomValues = [];
    [HsrField(Order = 10)] public RtLevelGroupInstanceInfo[] GroupInstanceList = [];
    [HsrField(Order = 11)] public RtLevelDimensionInfo[] DimensionList = [];
    [HsrField(Order = 12)] public Dictionary<uint, RtLevelGroupInstanceCommonInfo> GroupInstanceCommonMap = [];
    [HsrField(Order = 13)] public LevelValidNavmapSubmapConfig[] ValidSubmapList = [];
    [HsrField(Order = 14)] public bool IsRestartLevelGraph;
    [HsrField(Order = 15)] public bool EnableGroupStreaming = true;
    [HsrField(Order = 16)] public bool EnableGroupSpaceConflict = true;
    [HsrField(Order = 17)] public bool EnableGroupRegionStreaming = true;
    [HsrField(Order = 18)] public bool IsAreaMapping2D;
}
