using System.Numerics;
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public sealed class LevelNavmapInfo
{
    [HsrField(Order = 0)] public Vector3 OriginalCenter;
    [HsrField(Order = 1)] public Vector3 OriginalSize;
    [HsrField(Order = 2)] public NavmapAreaInfo[] AreaList = [];
    [HsrField(Order = 3)] public string BackgroundMapSprite = "";
    [HsrField(Order = 4)] public Vector2 BackgroundMapSpriteSize;
    [HsrField(Order = 5)] public bool CombineLayerAutomatic;
    [HsrField(Order = 6)] public float Scale;
    [HsrField(Order = 7)] public float CompleteScale;
    [HsrField(Order = 8)] public uint[] MapLayerList = [];
    [HsrField(Order = 9)] public float Rotation;
    [HsrField(Order = 10)] public NavmapSubmapInfo[] SubmapList = [];
    [HsrField(Order = 11)] public float UIScaleLowerRatio;
    [HsrField(Order = 12)] public float UIScaleUpperRatio;
    [HsrField(Order = 13)] public Vector2 UIDefaultCenter;
}

public sealed class NavmapAreaInfo
{
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public int AreaType;
    [HsrField(Order = 2)] public Vector2 PositionInCanvas;
    [HsrField(Order = 3)] public float ScaleInCanvas;
    [HsrField(Order = 4)] public bool IsHidden;
    [HsrField(Order = 5)] public MinimapVolumeInfo MinimapVolume = new();
    [HsrField(Order = 6)] public uint AnotherAreaID;
    [HsrField(Order = 7)] public uint AnotherFloorID;
    [HsrField(Order = 8)] public uint SortingID;
    [HsrField(Order = 9)] public uint[] RegionIDList = [];
    [HsrField(Order = 10)] public uint[] MapLayerList = [];
    [HsrField(Order = 11)] public float SubmapUIScaleLowerRatio;
    [HsrField(Order = 12)] public float SubmapUIScaleUpperRatio;
    [HsrField(Order = 13)] public Vector2 SubmapUIDefaultCenter;
}

public sealed class MinimapVolumeInfo
{
    [HsrField(Order = 0)] public Vector3 Center;
    [HsrField(Order = 1)] public Vector3 Size;
    [HsrField(Order = 2)] public Vector2[] SectionVertices = [];
    [HsrField(Order = 3)] public string Atlas = "";
    [HsrField(Order = 4)] public MinimapSectionInfo[] Sections = [];
    [HsrField(Order = 5)] public string BackgroundMapSprite = "";
    [HsrField(Order = 6)] public Vector2 BackgroundMapSpriteSize;
    [HsrField(Order = 7)] public Dictionary<int, string> RoadMapSpriteDict = [];
    [HsrField(Order = 8)] public Dictionary<int, string> ItemSpriteDict = [];
    [HsrField(Order = 9)] public Dictionary<int, MinimapLayerSpriteConfigCollection> RoadMapSpriteConfigDict = [];
    [HsrField(Order = 10)] public bool CombineLayerAutomatic;
    [HsrField(Order = 11)] public float Scale;
    [HsrField(Order = 12)] public float CompleteScale;
}

public sealed class MinimapSectionInfo
{
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public int MapLayerID;
    [HsrField(Order = 2)] public string Sprite = "";
    [HsrField(Order = 3)] public MinimapLayerSpriteInfo[] FSVSpriteList = [];
    [HsrField(Order = 4)] public bool IsRect;
    [HsrField(Order = 5)] public uint[] Indices = [];
    [HsrField(Order = 6)] public Vector2 UIPosition;
    [HsrField(Order = 7)] public bool InitialHidden;
    [HsrField(Order = 8)] public int Type;
    [HsrField(Order = 9)] public Vector2 Center;
    [HsrField(Order = 10)] public uint GroupID;
    [HsrField(Order = 11)] public uint PropID;
    [HsrField(Order = 12)] public string ReferencePropKey = "";
    [HsrField(Order = 13)] public Vector2[] Triangles = [];
    [HsrField(Order = 14)] public Vector2 Pivot;
    [HsrField(Order = 15)] public MinimapPassageInfo[] Passages = [];
}

public sealed class MinimapPassageInfo
{
    [HsrField(Order = 0)] public uint SectionID;
    [HsrField(Order = 1)] public Vector2 Position;
    [HsrField(Order = 2)] public Vector2 PerpendicularEdge;
    [HsrField(Order = 3)] public Vector2 Edge1to2;
}

public sealed class MinimapLayerSpriteInfo
{
    [HsrField(Order = 0)] public string FSVName = "";
    [HsrField(Order = 1)] public short FSVValue;
    [HsrField(Order = 2)] public string SpritePath = "";
}

public sealed class MinimapLayerSpriteConfigCollection
{
    [HsrField(Order = 0)] public MinimapLayerSpriteInfo[] List = [];
}

public sealed class NavmapSubmapInfo
{
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public int Type;
    [HsrField(Order = 2)] public uint AreaID;
    [HsrField(Order = 3)] public int DefaultLayer;
    [HsrField(Order = 4)] public uint ParentSubmapID;
}
