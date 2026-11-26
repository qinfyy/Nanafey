using AnimeSDK.HSR.DesignData.Config;
using Ellen.Resources.Config.Scene.Models;
using Serilog;

namespace Ellen.Resources.Config.Scene;

public sealed class SceneLoadOptions
{
    public bool AllowPartialGroups { get; init; }
}

public sealed class SceneLoader
{
    private readonly HsrConfigReader _reader;
    public SceneLoader(HsrConfigReader reader) { ArgumentNullException.ThrowIfNull(reader); _reader = reader; }
    public SceneCatalog Load(IEnumerable<SceneFloorRequest> requests, SceneLoadOptions? options = null, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(requests);
        options ??= new();
        List<SceneFloor> floors = [];
        List<SceneLoadFailure> failures = [];
        var distinctRequests = requests.Distinct().ToArray();
        foreach (var request in distinctRequests)
        {
            cancellation.ThrowIfCancellationRequested();
            string path = $"Config/LevelOutput/RuntimeFloor/P{request.PlaneID}_F{request.FloorID}.json";
            var info = _reader.Read<RtLevelFloorInfo>(path, cancellation);
            if (info.FloorID != request.FloorID) throw new InvalidDataException($"{path} 的 FloorID 不匹配：{info.FloorID}。");
            LevelNavmapInfo? navmap = null;
            if (!string.IsNullOrWhiteSpace(info.NavmapConfigPath))
            {
                try { navmap = _reader.Read<LevelNavmapInfo>(info.NavmapConfigPath, cancellation); }
                catch (Exception error) when (error is IOException or InvalidDataException or NotSupportedException)
                { Log.Warning("Scene Navmap 加载失败：{Path}，原因 {Reason}", info.NavmapConfigPath, error.Message); }
            }
            HashSet<uint> dimensionIds = [];
            foreach (var dimension in info.DimensionList)
            {
                if (!dimensionIds.Add(dimension.ID)) throw new InvalidDataException($"{path} 有重复 Dimension ID：{dimension.ID}。");
                foreach (uint index in dimension.GroupIndexList)
                    if (index >= info.GroupInstanceList.Length) throw new InvalidDataException($"{path} 的 Dimension {dimension.ID} 引用越界 Group 下标：{index}。");
            }
            Dictionary<uint, SceneGroup> groups = [];
            List<SceneLoadFailure> floorFailures = [];
            for (int index = 0; index < info.GroupInstanceList.Length; index++)
            {
                cancellation.ThrowIfCancellationRequested();
                var instance = info.GroupInstanceList[index];
                if (instance.IsDelete) continue;
                try
                {
                    if (string.IsNullOrEmpty(instance.GroupPath)) throw new InvalidDataException("GroupPath 为空。");
                    var group = _reader.Read<RtLevelGroupInfoBase>(instance.GroupPath, cancellation);
                    groups.Add((uint)index, new((uint)index, instance, group, info.GroupInstanceCommonMap.GetValueOrDefault(instance.ID)));
                }
                catch (Exception error) when (options.AllowPartialGroups && error is IOException or InvalidDataException or NotSupportedException)
                {
                    floorFailures.Add(new(instance.GroupPath, error.Message, instance.ID, (uint)index));
                    Log.Warning("Scene Group 加载失败，允许部分加载：{Path}，原因 {Reason}", instance.GroupPath, error.Message);
                }
                catch (Exception error)
                {
                    Log.Error(error, "Scene Group 加载失败：Plane={PlaneId}，Floor={FloorId}，GroupID={GroupId}，路径 {Path}",
                        request.PlaneID, request.FloorID, instance.ID, instance.GroupPath);
                    throw;
                }
            }
            floors.Add(new(new(request.PlaneID, request.FloorID), path, info, groups, floorFailures, navmap));
            failures.AddRange(floorFailures);
            Log.Information("Loaded Scene Floor：{Path}", path);
        }
        cancellation.ThrowIfCancellationRequested();
        return new(floors, failures);
    }
}
