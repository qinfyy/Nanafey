using Ellen.Configuration;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Config.Scene;
using Ellen.Resources.Config.Scene.Models;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;
using ScenePropState = Ellen.Resources.Config.Scene.Models.PropState;

namespace Ellen.Game.Scene;

public sealed class SceneMap(SceneLogic scene)
{
    internal static string PropKey(MapEntryRow entry, uint dimension, SceneGroup group, uint id) => $"{SceneLogic.Key(entry, dimension)}:{group.InstanceIndex}:{id}";
    internal uint PropState(MapEntryRow entry, uint dimension, SceneGroup group, LevelPropInfo prop)
    {
        uint state = scene.Data.PropStates.GetValueOrDefault(PropKey(entry, dimension, group, prop.ID), (uint)prop.State);
        if (prop.ChestID != 0 && scene.Data.OpenedChests.Contains(prop.ChestID)) return (uint)ScenePropState.ChestUsed;
        var row = GameTableCatalog.Instance.GetTable<MazePropExcel>().GetRowById(prop.PropID);
        // 与 LC unlockall 一致，所有支持 Open 的物件统一打开。
        if (!prop.IsDelete && row is not null && row.PropStateList.Contains(Ellen.Resources.Rows.PropState.Open)) return (uint)ScenePropState.Open;
        if (state != (uint)ScenePropState.CheckPointDisable || prop.IsDelete || prop.IsClientOnly || prop.MappingInfoID == 0) return state;
        bool completed = Config.GameData.CompleteAllMissions && dimension == 0 &&
            GameTableCatalog.Instance.GetTable<MazePlaneExcel>().GetData(entry.PlaneID).PlaneType is PlaneType.Town or PlaneType.Maze or PlaneType.Train;
        bool unlocked = scene.Data.UnlockedTeleports.GetValueOrDefault(SceneLogic.Key(entry, dimension), []).Contains(prop.MappingInfoID);
        if (!completed && !unlocked) return state;
        if (row is not null && row.PropStateList.Any(value => (uint)value == (uint)ScenePropState.CheckPointEnable) &&
            (row.PropType == PropType.PROP_SPRING && prop.AnchorID > 0 || IsActivityTeleport(prop.MappingInfoID))) return (uint)ScenePropState.CheckPointEnable;
        return state;
    }
    internal bool IsActivityTeleport(uint id)
    {
        var mappings = GameTableCatalog.Instance.GetTable<MappingInfoExcel>();
        var row = mappings.GetRowById(unchecked(id * 10 + scene.Owner.SaveData.Profile.WorldLevel)) ?? mappings.GetRowById(unchecked(id * 10));
        return row is not null && row.Type != MappingInfoType.NONE;
    }
    internal (SceneGroup Group, LevelPropInfo Prop)? GetTeleport(MapEntryRow entry, uint dimension, uint id)
    {
        // 同一 MappingInfoID 可出现在多个剧情组；沿用 LC，选择当前实际生效的物件。
        foreach (var group in SceneLogic.Floor(entry).GetDimensionGroups(dimension).OrderBy(group => group.InstanceIndex))
        {
            if (!scene.Groups.ShouldLoad(entry, dimension, group)) continue;
            foreach (var prop in group.Info.PropList)
                if (!prop.IsDelete && prop.MappingInfoID == id && prop.AnchorID > 0) return (group, prop);
        }
        return null;
    }
    internal bool IsTeleportUnlocked(MapEntryRow entry, uint dimension, uint id)
    {
        if (id == 0) return false;
        var floor = SceneLogic.Floor(entry);
        if (IsActivityTeleport(id))
            return floor.GetDimensionGroups(dimension).Where(group => !SceneGroupManager.IsDeleted(group))
                .Any(group => group.Info.PropList.Any(prop => !prop.IsDelete && prop.MappingInfoID == id) ||
                    group.Info.NPCList.Any(npc => !npc.IsDelete && npc.MappingInfoID == id));
        var teleport = GetTeleport(entry, dimension, id);
        return teleport is { } point && PropState(entry, dimension, point.Group, point.Prop) == (uint)ScenePropState.CheckPointEnable;
    }
    private IEnumerable<uint> Teleports(MapEntryRow entry, uint dimension) => SceneLogic.Floor(entry).GetDimensionGroups(dimension)
        .Where(group => !SceneGroupManager.IsDeleted(group))
        .SelectMany(group => group.Info.PropList.Where(prop => !prop.IsDelete && prop.MappingInfoID != 0 && (prop.AnchorID > 0 || IsActivityTeleport(prop.MappingInfoID)))
            .Select(prop => prop.MappingInfoID).Concat(group.Info.NPCList.Where(npc => !npc.IsDelete && npc.MappingInfoID != 0 && IsActivityTeleport(npc.MappingInfoID))
                .Select(npc => npc.MappingInfoID)))
        .Distinct().Where(id => IsTeleportUnlocked(entry, dimension, id)).Order();
    private uint Dimension(MapEntryRow entry, SceneFloor floor) => entry.PlaneID == scene.Entry.PlaneID && entry.FloorID == scene.Entry.FloorID
        ? scene.Data.DimensionId : floor.DefaultDimensionID;
    public IEnumerable<uint> Teleports(IEnumerable<uint> entries)
    {
        var requested = entries.Where(id => id != 0).ToHashSet();
        bool all = requested.Count == 0 && Config.GameData.CompleteAllMissions;
        return GameTableCatalog.Instance.GetTable<MapEntranceExcel>().Rows.Where(entry => all || requested.Contains(entry.ID))
            .Where(entry => GameTableCatalog.Instance.Scenes.Floors.ContainsKey(new(entry.PlaneID, entry.FloorID)))
            .DistinctBy(entry => (entry.PlaneID, entry.FloorID))
            .SelectMany(entry => Teleports(entry, Dimension(entry, SceneLogic.Floor(entry)))).Distinct().Order();
    }
    public IEnumerable<EnteredSceneInfo> Entered() => GameTableCatalog.Instance.GetTable<MapEntranceExcel>().Rows
        .Where(entry => scene.Data.VisitedEntries.Contains(entry.ID) || Config.GameData.CompleteAllMissions &&
            (entry.FinishMainMissionList.Length > 0 || entry.FinishSubMissionList.Length > 0))
        .Where(entry => GameTableCatalog.Instance.Scenes.Floors.ContainsKey(new(entry.PlaneID, entry.FloorID)))
        .DistinctBy(entry => (entry.PlaneID, entry.FloorID)).OrderBy(entry => entry.PlaneID).ThenBy(entry => entry.FloorID)
        .Select(entry => new EnteredSceneInfo { PlaneId = entry.PlaneID, FloorId = entry.FloorID });
    internal Dictionary<string, int> SavedValues(MapEntryRow entry, uint dimensionId)
    {
        Dictionary<string, int> values = [];
        var floor = SceneLogic.Floor(entry);
        if (floor.Dimensions.TryGetValue(dimensionId, out var dimension))
            foreach (var value in dimension.SavedValues.Where(value => !value.IsDelete)) values[value.Name] = value.DefaultValue;
        string prefix = SceneLogic.Key(entry, dimensionId) + ":";
        foreach (var value in scene.Data.FloorValues)
            if (value.Key.StartsWith(prefix, StringComparison.Ordinal)) values[value.Key[prefix.Length..]] = value.Value;
        return values;
    }
    internal void ScopeSavedValues()
    {
        var legacy = scene.Data.FloorValues.Where(value => !value.Key.Contains(':')).ToArray();
        if (legacy.Length == 0) return;
        string prefix = SceneLogic.Key(scene.Entry, scene.Data.DimensionId) + ":";
        foreach (var value in legacy) { scene.Data.FloorValues.TryAdd(prefix + value.Key, value.Value); scene.Data.FloorValues.Remove(value.Key); }
        scene.Owner.MarkDirty(false);
    }
    internal IEnumerable<uint> OpenedChests(MapEntryRow entry, uint dimensionId)
    {
        var chests = SceneLogic.Floor(entry).GetDimensionGroups(dimensionId).SelectMany(group => group.Info.PropList)
            .Where(prop => !prop.IsDelete && prop.ChestID != 0).Select(prop => prop.ChestID).ToHashSet();
        return scene.Data.OpenedChests.Where(chests.Contains);
    }
    public SceneMapInfo ToProto(uint floorId)
    {
        var entries = GameTableCatalog.Instance.GetTable<MapEntranceExcel>().Rows;
        var entry = scene.Entry.FloorID == floorId ? scene.Entry : entries.FirstOrDefault(row => row.FloorID == floorId &&
            GameTableCatalog.Instance.Scenes.Floors.ContainsKey(new(row.PlaneID, row.FloorID)));
        if (entry is null) return new SceneMapInfo { FloorId = floorId, SceneIdentifier = new SceneIdentifier { FloorId = floorId }, Retcode = 1 };
        var floor = SceneLogic.Floor(entry); uint dimension = Dimension(entry, floor);
        SceneMapInfo result = new() { EntryId = entry.ID, FloorId = floorId, DimensionId = dimension,
            SceneIdentifier = new SceneIdentifier { FloorId = floorId }, ClientGroupMissionInfo = scene.Owner.Missions.SceneInfo(floor, dimension) };
        result.LightenSectionList.Add(SceneLogic.MapSections(floor, dimension));
        foreach (var group in floor.GetDimensionGroups(dimension).Where(group => !SceneGroupManager.IsDeleted(group)).OrderBy(group => group.InstanceIndex))
        {
            MapInfoGroup properties = new() { GroupId = group.Instance.ID };
            foreach (var property in group.Info.GroupPropertyMap.Values.Where(property => property.Side == GroupPropertySide.ServerClient))
                properties.PropertyMap.Add(property.Name, scene.Administration.GroupProperty(entry, dimension, group, property.Name, property.DefaultValue));
            result.GroupList.Add(properties);
            foreach (var prop in group.Info.PropList.Where(prop => !prop.IsDelete))
                result.MapInfoPropList.Add(new MapInfoProp { GroupId = group.Instance.ID, ConfigId = prop.ID, State = PropState(entry, dimension, group, prop) });
        }
        result.UnlockTeleportList.Add(Teleports(entry, dimension)); result.OpenedChestIdList.Add(OpenedChests(entry, dimension));
        result.FloorSavedValueMap.Add(SavedValues(entry, dimension));
        return result;
    }
}
