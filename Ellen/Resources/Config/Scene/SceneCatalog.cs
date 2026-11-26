using System.Collections.Frozen;
using Ellen.Resources.Config.Scene.Models;

namespace Ellen.Resources.Config.Scene;

public readonly record struct SceneFloorKey(uint PlaneID, uint FloorID);
public sealed record SceneFloorRequest(uint PlaneID, uint FloorID);
public sealed record SceneLoadFailure(string Path, string Reason, uint? GroupID = null, uint? InstanceIndex = null);
public enum SceneResourceState { NotRequested, Missing, Loaded, Unsupported }
public sealed record SceneResourceReference(string Path, SceneResourceState State);

public sealed class SceneGroup
{
    public uint InstanceIndex { get; }
    public RtLevelGroupInstanceInfo Instance { get; }
    public RtLevelGroupInfoBase Info { get; }
    public RtLevelGroupInstanceCommonInfo? Common { get; }
    public SceneResourceReference LevelGraph { get; }
    internal SceneGroup(uint instanceIndex, RtLevelGroupInstanceInfo instance, RtLevelGroupInfoBase info, RtLevelGroupInstanceCommonInfo? common)
    {
        InstanceIndex = instanceIndex; Instance = instance; Info = info; Common = common;
        LevelGraph = new(info.LevelGraph, SceneResourceState.NotRequested);
    }
}

public sealed class SceneFloor
{
    public SceneFloorKey Key { get; }
    public string Path { get; }
    public RtLevelFloorInfo Info { get; }
    public IReadOnlySet<uint> Sections { get; }
    public IReadOnlySet<uint> InitialSections { get; }
    // GroupIndexList 引用原始实例数组下标；不同 Dimension 可以使用相同 Group ID。
    public FrozenDictionary<uint, SceneGroup> Groups { get; }
    public FrozenDictionary<uint, IReadOnlyList<SceneGroup>> GroupsByID { get; }
    public FrozenDictionary<uint, RtLevelDimensionInfo> Dimensions { get; }
    public IReadOnlyList<SceneLoadFailure> Failures { get; }
    public SceneResourceReference Navmap { get; }
    public SceneResourceReference Region { get; }
    public bool GroupsComplete => Failures.Count == 0;

    internal SceneFloor(SceneFloorKey key, string path, RtLevelFloorInfo info, Dictionary<uint, SceneGroup> groups,
        List<SceneLoadFailure> failures, LevelNavmapInfo? navmap)
    {
        Key = key; Path = path; Info = info; Groups = groups.ToFrozenDictionary(); Failures = failures.AsReadOnly();
        var areas = (navmap?.AreaList ?? []).Where(area => area.AnotherFloorID == 0 || area.AnotherFloorID == info.FloorID).ToArray();
        Sections = areas.SelectMany(area => area.MinimapVolume.Sections).Select(section => section.ID).ToHashSet();
        InitialSections = areas.Where(area => !area.IsHidden).SelectMany(area => area.MinimapVolume.Sections)
            .Where(section => !section.InitialHidden).Select(section => section.ID).ToHashSet();
        GroupsByID = groups.Values.OrderBy(group => group.InstanceIndex).GroupBy(group => group.Instance.ID)
            .ToFrozenDictionary(group => group.Key, group => (IReadOnlyList<SceneGroup>)Array.AsReadOnly(group.ToArray()));
        Dimensions = info.DimensionList.ToFrozenDictionary(dimension => dimension.ID);
        Navmap = new(info.NavmapConfigPath, SceneResourceState.NotRequested);
        Region = new(info.RegionConfigPath, SceneResourceState.NotRequested);
    }

    public IReadOnlyList<SceneGroup> GetGroupsByID(uint groupID) => GroupsByID.GetValueOrDefault(groupID) ?? [];
    public bool HasDimension(uint dimensionID) => Dimensions.ContainsKey(dimensionID) || dimensionID == 0 && Dimensions.Count == 0;
    public uint DefaultDimensionID => HasDimension(0) ? 0 : Info.DimensionList[0].ID;
    public IEnumerable<SceneGroup> GetDimensionGroups(uint dimensionID)
    {
        if (dimensionID == 0 && Dimensions.Count == 0)
        {
            foreach (var group in Groups.Values.OrderBy(group => group.InstanceIndex)) yield return group;
            yield break;
        }
        if (!Dimensions.TryGetValue(dimensionID, out var dimension)) throw new KeyNotFoundException($"Dimension {dimensionID} 不存在。");
        foreach (uint index in dimension.GroupIndexList) if (Groups.TryGetValue(index, out var group)) yield return group;
    }

    public (SceneGroup Group, LevelAnchorInfo Anchor) ResolveAnchor(uint dimensionID, uint groupID, uint anchorID)
    {
        var groups = GetDimensionGroups(dimensionID).ToArray();
        if (anchorID == 0)
        {
            // MapEntrance 的 0/0 表示使用楼层出生点；StartGroupIndex 是实例数组下标，不是 Group ID。
            var dimension = Dimensions.GetValueOrDefault(dimensionID);
            uint index = dimension?.StartGroupIndex ?? Info.StartGroupIndex;
            anchorID = dimension?.StartAnchorID ?? Info.StartAnchorID;
            var start = groups.FirstOrDefault(group => group.InstanceIndex == index)
                ?? throw new InvalidDataException($"{Path} 的出生 Group 未加载：Dimension={dimensionID}, Index={index}。");
            groups = [start]; groupID = start.Instance.ID;
        }
        var matches = groups.Where(group => group.Instance.ID == groupID && !group.Instance.IsDelete)
            .SelectMany(group => group.Info.AnchorList.Where(anchor => anchor.ID == anchorID && !anchor.IsDelete).Select(anchor => (group, anchor))).ToArray();
        if (matches.Length != 1)
            throw new InvalidDataException($"{Path} 的场景锚点缺失或实例不唯一：Dimension={dimensionID}, Group={groupID}, Anchor={anchorID}, Matches={matches.Length}。");
        return matches[0];
    }
}

public sealed class SceneCatalog
{
    public static SceneCatalog Empty { get; } = new([], []);
    public FrozenDictionary<SceneFloorKey, SceneFloor> Floors { get; }
    public IReadOnlyList<SceneLoadFailure> Failures { get; }
    public bool GroupsComplete => Failures.Count == 0;
    internal SceneCatalog(IEnumerable<SceneFloor> floors, List<SceneLoadFailure> failures)
    {
        Floors = floors.ToFrozenDictionary(floor => floor.Key);
        Failures = failures.AsReadOnly();
    }
}
