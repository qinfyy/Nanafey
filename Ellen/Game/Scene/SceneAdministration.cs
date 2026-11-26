using Ellen.Resources;
using Ellen.Resources.Config.Scene;
using Ellen.Resources.Config.Scene.Models;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game.Scene;

public sealed class SceneAdministration(SceneLogic scene)
{
    public void EnterPlane(uint planeId, uint? floorId)
    {
        scene.Owner.RequireLock();
        var plane = GameTableCatalog.Instance.GetTable<MazePlaneExcel>().GetData(planeId);
        uint floor = floorId ?? plane.StartFloorID;
        var entries = GameTableCatalog.Instance.GetTable<MapEntranceExcel>().Rows.Where(entry => entry.PlaneID == planeId && entry.FloorID == floor)
            .OrderBy(entry => entry.ID).ToArray();
        var entry = entries.FirstOrDefault(item => item.FinishMainMissionList.All(scene.Owner.Missions.MainFinished) && item.FinishSubMissionList.All(scene.Owner.Missions.SubFinished) &&
            item.BeginMainMissionList.All(id => scene.Owner.Missions.MainStatus(id) != Ellen.Proto.MissionStatus.MissionNone))
            ?? throw new PlayerActionException(1, "该平面和楼层没有可用入口。");
        scene.Enter(entry.ID, 0);
    }
    public void Refresh() { scene.Owner.RequireLock(); scene.Owner.Save(); scene.SendEntry(); }
    public void SetFloorValue(string name, int value)
    {
        scene.Owner.RequireLock();
        var floor = SceneLogic.Floor(scene.Entry);
        var row = floor.Dimensions.GetValueOrDefault(scene.Data.DimensionId)?.SavedValues.FirstOrDefault(item => !item.IsDelete && item.Name == name)
            ?? throw new PlayerActionException(1, "当前楼层没有该保存值。");
        if (row.AllowedValues.Length > 0 ? !row.AllowedValues.Contains(checked((short)value)) : value < row.MinValue || value > row.MaxValue)
            throw new PlayerActionException(1, "楼层保存值超出配置范围。");
        scene.Data.FloorValues[SceneLogic.Key(scene.Entry, scene.Data.DimensionId) + ":" + name] = value;
        scene.Owner.MarkDirty(false); Refresh();
    }
    public void UnlockFloorValues()
    {
        scene.Owner.RequireLock();
        var values = SceneLogic.Floor(scene.Entry).Dimensions.GetValueOrDefault(scene.Data.DimensionId)?.SavedValues ?? [];
        string prefix = SceneLogic.Key(scene.Entry, scene.Data.DimensionId) + ":";
        foreach (var value in values.Where(value => !value.IsDelete))
            scene.Data.FloorValues[prefix + value.Name] = value.AllowedValues.Length > 0 ? value.AllowedValues.Max() : value.MaxValue;
        scene.Owner.MarkDirty(false); Refresh();
    }
    public void ResetFloorValues(uint? floorId = null)
    {
        scene.Owner.RequireLock(); uint floor = floorId ?? scene.Entry.FloorID;
        string prefix = $"{scene.Entry.PlaneID}:{floor}:";
        var keys = scene.Data.FloorValues.Keys.Where(key => key.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        foreach (string key in keys) scene.Data.FloorValues.Remove(key);
        scene.Owner.MarkDirty(false);
        if (floor == scene.Entry.FloorID) Refresh(); else scene.Owner.Save();
    }
    internal int GroupProperty(MapEntryRow entry, uint dimension, SceneGroup group, string name, int fallback) => name switch
    {
        "Lock" => 0,
        "PlateArrived" => 2,
        _ => scene.Data.GroupProperties.GetValueOrDefault(SceneLogic.Key(entry, dimension) + $":{group.InstanceIndex}:{name}", fallback)
    };
    public void SetGroupProperty(uint groupId, string name, int value)
    {
        scene.Owner.RequireLock();
        var groups = SceneLogic.Floor(scene.Entry).GetDimensionGroups(scene.Data.DimensionId)
            .Where(group => group.Instance.ID == groupId && scene.Groups.ShouldLoad(scene.Entry, scene.Data.DimensionId, group) &&
                group.Info.GroupPropertyMap.Values.Any(property => property.Name == name && property.Side == GroupPropertySide.ServerClient)).ToArray();
        if (groups.Length == 0) throw new PlayerActionException(1, "未找到已加载场景组的同步属性。");
        foreach (var group in groups) scene.Data.GroupProperties[SceneLogic.Key(scene.Entry, scene.Data.DimensionId) + $":{group.InstanceIndex}:{name}"] = value;
        scene.Owner.MarkDirty(false); Refresh();
    }
    public string Describe() => $"Entry={scene.Entry.ID}, Plane={scene.Entry.PlaneID}, Floor={scene.Entry.FloorID}, Dimension={scene.Data.DimensionId}, " +
        $"Pos=({scene.Data.PosX},{scene.Data.PosY},{scene.Data.PosZ})";
    public IEnumerable<string> DescribeGroups() => SceneLogic.Floor(scene.Entry).GetDimensionGroups(scene.Data.DimensionId).Select(group =>
        $"Group={group.Instance.ID}, Index={group.InstanceIndex}, Loaded={scene.Groups.ShouldLoad(scene.Entry, scene.Data.DimensionId, group)}");
    public string DescribeState() => string.Join(", ", scene.Map.SavedValues(scene.Entry, scene.Data.DimensionId).Select(item => $"{item.Key}={item.Value}"));
}
