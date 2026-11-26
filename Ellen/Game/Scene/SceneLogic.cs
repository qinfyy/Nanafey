using Ellen.Configuration;
using Ellen.Database;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Config.Scene;
using Ellen.Resources.Config.Scene.Models;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;
using Serilog;

namespace Ellen.Game.Scene;

public sealed class SceneLogic : PlayerLogicBase
{
    internal Player Owner => Player;
    internal SceneData Data => Player.SaveData.Scene;
    internal MapEntryRow Entry => GameTableCatalog.Instance.GetTable<MapEntranceExcel>().GetData(Data.EntryId);
    public ulong MapRuntimeId => ((ulong)Player.Uid << 32) | Data.RuntimeSequence;
    public SceneMap Map { get; }
    public SceneEntities Entities { get; }
    public SceneGroupManager Groups { get; }
    public SceneInteraction Interaction { get; }
    public SceneAdministration Administration { get; }

    public SceneLogic(Player player) : base(player)
    {
        Groups = new(this); Map = new(this); Entities = new(this); Interaction = new(this); Administration = new(this);
    }

    internal static SceneFloor Floor(MapEntryRow entry) => GameTableCatalog.Instance.Scenes.Floors.GetValueOrDefault(new(entry.PlaneID, entry.FloorID))
        ?? throw new PlayerActionException(1, $"场景资源未加载：Plane={entry.PlaneID}, Floor={entry.FloorID}。");
    internal static string Key(MapEntryRow entry, uint dimension) => $"{entry.PlaneID}:{entry.FloorID}:{dimension}";
    public override void OnCreate() => EnterInitialScene();
    public override void OnLoad()
    {
        var floor = Floor(Entry);
        if (!floor.HasDimension(Data.DimensionId)) throw new InvalidDataException("存档 Dimension 不存在。");
        Map.ScopeSavedValues();
        if (Player.SaveData.Version == 1 && Data.EntryId == 1000201 && Config.GameData.InitialSceneEntryId != 1000201)
        {
            EnterInitialScene();
            Log.Information("玩家 {Uid} 的旧列车出生点已迁移至入口 {EntryId}", Player.Uid, Data.EntryId);
        }
    }
    private void EnterInitialScene()
    {
        Enter(Config.GameData.InitialSceneEntryId, 0, false);
        if (Config.GameData.InitialPosition is [int x, int y, int z])
            SetPosition(new MotionInfo { Pos = new Vector { X = x, Y = y, Z = z }, Rot = new Vector() });
    }
    public override void OnLogin() { Data.RuntimeSequence = checked(Data.RuntimeSequence + 1); Player.MarkDirty(false); }
    public void ValidateMap(ulong runtime, uint entry = 0)
    {
        if (runtime != MapRuntimeId || entry != 0 && entry != Data.EntryId) throw new PlayerActionException(1, "场景实例不匹配。");
    }
    internal static int Millimeters(double value)
    {
        if (!double.IsFinite(value)) throw new InvalidDataException("场景坐标无效。");
        return checked((int)Math.Round(value * 1000));
    }
    internal static MotionInfo Transform(SceneGroup group, NamedLevelObjectInfo local)
    {
        double radians = group.Instance.RotY * Math.PI / 180, sin = Math.Sin(radians), cos = Math.Cos(radians);
        return new() { Pos = new Vector { X = Millimeters(group.Instance.PosX + local.PosX * cos + local.PosZ * sin),
            Y = Millimeters(group.Instance.PosY + local.PosY), Z = Millimeters(group.Instance.PosZ - local.PosX * sin + local.PosZ * cos) },
            Rot = new Vector { Y = Millimeters(group.Instance.RotY + local.RotY) } };
    }
    internal MotionInfo PlayerMotion() => new() { Pos = new Vector { X = Data.PosX, Y = Data.PosY, Z = Data.PosZ }, Rot = new Vector { Y = Data.RotY } };
    private void SetPosition(MotionInfo motion)
    {
        var pos = motion.Pos ?? new Vector();
        Data.PosX = pos.X; Data.PosY = pos.Y; Data.PosZ = pos.Z; Data.RotY = motion.Rot?.Y ?? 0; Player.MarkDirty(false);
    }
    internal MotionInfo AnchorPosition(MapEntryRow entry, uint dimension, uint groupId, uint anchorId)
    {
        var floor = Floor(entry);
        if (anchorId == 0)
        {
            var start = floor.ResolveAnchor(dimension, groupId, anchorId);
            return Transform(start.Group, start.Anchor);
        }
        var matches = floor.GetDimensionGroups(dimension).Where(group => !SceneGroupManager.IsDeleted(group) && group.Instance.ID == groupId)
            .SelectMany(group => group.Info.AnchorList.Where(anchor => anchor.ID == anchorId && !anchor.IsDelete).Select(anchor => (Group: group, Anchor: anchor)))
            .OrderByDescending(item => Groups.ShouldLoad(entry, dimension, item.Group)).ThenBy(item => item.Group.InstanceIndex).ToArray();
        if (matches.Length == 0) throw new PlayerActionException(1, $"场景锚点不存在：Group={groupId}, Anchor={anchorId}。");
        return Transform(matches[0].Group, matches[0].Anchor);
    }
    public bool Enter(uint entryId, uint teleportId, bool notify = true)
    {
        Player.RequireLock();
        var entry = GameTableCatalog.Instance.GetTable<MapEntranceExcel>().GetRowById(entryId)
            ?? throw new PlayerActionException(1, "场景入口不存在。");
        var floor = Floor(entry);
        if (!entry.FinishMainMissionList.All(Player.Missions.MainFinished) || !entry.FinishSubMissionList.All(Player.Missions.SubFinished) ||
            entry.BeginMainMissionList.Any(id => Player.Missions.MainStatus(id) == MissionStatus.MissionNone)) throw new PlayerActionException(1, "入口任务条件未满足。");
        bool sameFloor = Data.EntryId != 0 && Entry.PlaneID == entry.PlaneID && Entry.FloorID == entry.FloorID;
        uint dimension = sameFloor && floor.HasDimension(Data.DimensionId) ? Data.DimensionId : floor.DefaultDimensionID;
        MotionInfo position;
        if (teleportId == 0) position = AnchorPosition(entry, dimension, entry.StartGroupID, entry.StartAnchorID);
        else
        {
            if (!Map.IsTeleportUnlocked(entry, dimension, teleportId)) throw new PlayerActionException(1, "传送锚点未解锁或不属于目标地图。");
            var teleport = Map.GetTeleport(entry, dimension, teleportId);
            position = teleport is { } point ? AnchorPosition(entry, dimension, point.Prop.AnchorGroupID, point.Prop.AnchorID)
                : AnchorPosition(entry, dimension, entry.StartGroupID, entry.StartAnchorID);
        }
        bool changed = !sameFloor || dimension != Data.DimensionId;
        uint sequence = changed ? checked(Data.RuntimeSequence + 1) : Data.RuntimeSequence;
        if (Data.EntryId != 0) Map.ScopeSavedValues();
        Data.EntryId = entryId; Data.DimensionId = dimension; Data.RuntimeSequence = sequence; SetPosition(position);
        if (!Data.VisitedEntries.Contains(entryId)) Data.VisitedEntries = [.. Data.VisitedEntries, entryId];
        Player.MarkDirty(false); Player.Trigger(PlayerEventType.SceneEntered, checked((int)entryId));
        if (notify) { Player.Save(); SendEntry(); }
        return changed;
    }
    public void SendEntry() => Player.Send(CmdIds.EnterSceneByServerScNotify,
        new EnterSceneByServerScNotify { Scene = ToProto(), Lineup = Player.Lineups.ToProto(Player.Lineups.Current) });
    public SceneInfo ToProto()
    {
        var floor = Floor(Entry); var plane = GameTableCatalog.Instance.GetTable<MazePlaneExcel>().GetData(Entry.PlaneID);
        SceneInfo result = new() { EntryId = Entry.ID, PlaneId = Entry.PlaneID, FloorId = Entry.FloorID, DimensionId = Data.DimensionId,
            WorldId = plane.WorldID, GameModeType = (uint)plane.PlaneType, ClientPosVersion = 1,
            MapRuntimeId = MapRuntimeId, SceneIdentifier = new SceneIdentifier { FloorId = Entry.FloorID },
            ClientGroupMissionInfo = Player.Missions.SceneInfo(floor, Data.DimensionId), LeaderEntityId = Entities.LeaderEntityId };
        result.LightenSectionList.Add(MapSections(floor, Data.DimensionId));
        result.FloorSavedValueMap.Add(Map.SavedValues(Entry, Data.DimensionId)); result.OpenedChestIdList.Add(Map.OpenedChests(Entry, Data.DimensionId));
        result.EntityGroupList.Add(Entities.BuildGroups());
        return result;
    }
    internal static IEnumerable<uint> MapSections(SceneFloor floor, uint dimensionId)
    {
        var dimension = floor.Dimensions.GetValueOrDefault(dimensionId);
        return dimension?.UnlockAllMapSectionOnInitial == true ? floor.Sections : floor.InitialSections;
    }
    private static void ValidateMotion(EntityMotion movement)
    {
        if (movement.Motion is null) throw new PlayerActionException(1, "移动数据缺失。");
        if (movement.Motion.Pos is { } pos && (Math.Abs((long)pos.X) > 100000000 || Math.Abs((long)pos.Y) > 100000000 || Math.Abs((long)pos.Z) > 100000000))
            throw new PlayerActionException(1, "移动坐标超出范围。");
    }
    public void Move(SceneEntityMoveCsReq request)
    {
        Player.RequireLock();
        ValidateMap(request.MapRuntimeId, request.EntryId);
        foreach (var movement in request.EntityMotionList) ValidateMotion(movement);
        // 与 LC 一致：场景实体也会随包上报，只有己方角色移动写入玩家位置。
        var actors = Player.Lineups.Current.Slots.Keys.Select(SceneEntities.ActorEntityId).ToHashSet();
        foreach (var movement in request.EntityMotionList)
            if (actors.Contains(movement.EntityId)) SetPosition(movement.Motion);
    }
    public void Teleport(SceneEntityTeleportCsReq request)
    {
        Player.RequireLock();
        ValidateMap(request.MapRuntimeId, request.EntryId);
        if (request.EntityMotion is not { } motion) throw new PlayerActionException(1, "传送实体缺失。");
        ValidateMotion(motion);
        if (!Player.Lineups.Current.Slots.Keys.Any(slot => SceneEntities.ActorEntityId(slot) == motion.EntityId))
            throw new PlayerActionException(1, "传送实体不是己方角色。");
        SetPosition(motion.Motion);
    }
}
