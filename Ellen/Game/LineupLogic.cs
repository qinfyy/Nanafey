using Ellen.Database;
using Ellen.Proto;

namespace Ellen.Game;

public sealed class LineupLogic(Player player) : PlayerLogicBase(player)
{
    private Dictionary<uint, LineupData> Data => Player.SaveData.Lineups;
    public uint CurrentIndex => Player.SaveData.CurrentLineup;
    public LineupData Current => Get(CurrentIndex);
    public override void OnCreate()
    {
        for (uint index = 0; index < 4; index++) Data[index] = new() { Index = index };
        uint slot = 0; foreach (var avatar in Player.Characters.BaseAvatars.Take(4)) Data[0].Slots.Add(slot++, avatar.AvatarId);
        Player.MarkDirty();
    }
    public override void OnLoad()
    {
        if (!Data.TryGetValue(CurrentIndex, out var active) || active.Slots.Count == 0) throw new InvalidDataException("当前队伍为空或不存在。");
        foreach (var lineup in Data.Values)
            if (lineup.Slots.Keys.Any(slot => slot > 3) || lineup.Slots.Values.Any(id => !Player.SaveData.Avatars.ContainsKey(id)) ||
                lineup.Slots.Values.Distinct().Count() != lineup.Slots.Count) throw new InvalidDataException("队伍存档无效。");
    }
    public LineupData Get(uint index) => Data.GetValueOrDefault(index) ?? throw new PlayerActionException(1, "队伍不存在。");
    public void Join(uint index, uint slot, uint avatarId, AvatarType type, ExtraLineupType extra)
    {
        if (slot > 3 || (int)type != 3 || (int)extra != 0) throw new PlayerActionException(1, "暂不支持临时角色与特殊队伍。");
        avatarId = Player.Characters.BaseId(avatarId); Player.Characters.Get(avatarId); var lineup = Get(index);
        foreach (uint old in lineup.Slots.Where(item => item.Value == avatarId).Select(item => item.Key).ToArray()) lineup.Slots.Remove(old);
        lineup.Slots[slot] = avatarId; RepairLeader(lineup); Changed(lineup);
    }
    public void Quit(uint index, uint avatarId)
    {
        var lineup = Get(index); var slots = lineup.Slots.Where(item => item.Value == avatarId).Select(item => item.Key).ToArray();
        if (slots.Length == 0 || lineup.Slots.Count == 1) throw new PlayerActionException(1, "队伍至少保留一名角色。");
        foreach (uint slot in slots) lineup.Slots.Remove(slot);
        RepairLeader(lineup); Changed(lineup);
    }
    public void Replace(ReplaceLineupCsReq request)
    {
        Player.RequireLock();
        if ((int)request.ExtraLineupType != 0 || request.GameStoryLineId != 0 || request.IsVirtual)
            throw new PlayerActionException(1, "特殊队伍与剧情队伍尚未接入。");
        var lineup = Get(request.Index);
        if (request.Slots.Count > 4 || request.Slots.Count == 0 && request.Index == CurrentIndex)
            throw new PlayerActionException(1, "队伍最多四名角色，当前队伍不能为空。");
        Dictionary<uint, uint> slots = []; HashSet<uint> avatars = [];
        foreach (var slot in request.Slots)
        {
            if (slot.Slot > 3 || (int)slot.AvatarType != 3 || slot.AssistUid != 0)
                throw new PlayerActionException(1, "队伍槽位无效或角色类型暂不支持。");
            uint id = Player.Characters.BaseId(slot.Id); Player.Characters.Get(id);
            if (!slots.TryAdd(slot.Slot, id) || !avatars.Add(id)) throw new PlayerActionException(1, "队伍槽位或角色重复。");
        }
        var previous = lineup.Slots.ToDictionary();
        lineup.Slots = slots;
        lineup.LeaderSlot = slots.ContainsKey(request.LeaderSlot) ? request.LeaderSlot : slots.Count == 0 ? 0 : slots.Keys.Min();
        Player.MarkDirty(false); Player.Save();
        if (request.Index == CurrentIndex) Player.Scene.Entities.SyncLineup(previous);
        Player.Send(CmdIds.SyncLineupNotify, new SyncLineupNotify { Lineup = ToProto(lineup) });
    }
    public void Swap(uint index, uint source, uint target)
    {
        if (source > 3 || target > 3 || source == target) throw new PlayerActionException(1, "队伍槽位无效。");
        var lineup = Get(index); uint a = lineup.Slots.GetValueOrDefault(source), b = lineup.Slots.GetValueOrDefault(target);
        if (a == 0 && b == 0) throw new PlayerActionException(1, "不能交换两个空槽位。");
        lineup.Slots.Remove(source); lineup.Slots.Remove(target);
        if (a != 0) lineup.Slots[target] = a; if (b != 0) lineup.Slots[source] = b;
        if (lineup.LeaderSlot == source) lineup.LeaderSlot = target; else if (lineup.LeaderSlot == target) lineup.LeaderSlot = source;
        RepairLeader(lineup); Changed(lineup);
    }
    public void Switch(uint index)
    {
        var lineup = Get(index); if (lineup.Slots.Count == 0) throw new PlayerActionException(1, "无法切换到空队伍。");
        Player.SaveData.CurrentLineup = index; Changed(lineup);
    }
    public void SetLeader(uint slot)
    {
        if (!Current.Slots.ContainsKey(slot)) throw new PlayerActionException(1, "队长槽位为空。");
        Current.LeaderSlot = slot; Changed(Current);
    }
    public void Rename(uint index, string name)
    {
        if (name.Length > 20 || name.Any(char.IsControl)) throw new PlayerActionException(1, "队伍名称无效。");
        var lineup = Get(index); lineup.Name = name.Trim(); Changed(lineup);
    }
    public void RefillTechniquePoints()
    {
        Player.RequireLock(); Current.Mp = 5; Player.MarkDirty();
    }
    public void RefillEnergy()
    {
        Player.RequireLock();
        foreach (uint id in Current.Slots.Values) Player.Characters.RefillEnergy(id);
    }
    public void SendCurrent() => Player.Send(CmdIds.SyncLineupNotify, new SyncLineupNotify { Lineup = ToProto(Current) });
    public void ReplaceAvatar(uint previous, uint current)
    {
        foreach (var lineup in Data.Values)
        {
            bool changed = false;
            foreach (uint slot in lineup.Slots.Where(item => item.Value == previous).Select(item => item.Key).ToArray()) { lineup.Slots[slot] = current; changed = true; }
            if (changed) Changed(lineup);
        }
    }
    private static void RepairLeader(LineupData lineup) { if (!lineup.Slots.ContainsKey(lineup.LeaderSlot)) lineup.LeaderSlot = lineup.Slots.Keys.Min(); }
    private void Changed(LineupData lineup) { Player.MarkDirty(); Player.Send(CmdIds.SyncLineupNotify, new SyncLineupNotify { Lineup = ToProto(lineup) }); }
    public LineupInfo ToProto(LineupData lineup)
    {
        LineupInfo result = new() { Index = lineup.Index, Name = lineup.Name, LeaderSlot = lineup.LeaderSlot, Mp = lineup.Mp, MaxMp = 5 };
        foreach (var (slot, id) in lineup.Slots.OrderBy(item => item.Key))
        {
            uint activeId = Player.Characters.ActivePath(id); var avatar = Player.Characters.Get(activeId);
            result.AvatarList.Add(new LineupAvatar { Id = activeId, Slot = slot, AvatarType = (AvatarType)3, Hp = avatar.Hp,
                SpBar = new SpBarInfo { CurSp = avatar.Sp, MaxSp = 10000 } });
        }
        return result;
    }
    public IEnumerable<LineupInfo> All() => Data.Values.OrderBy(item => item.Index).Select(ToProto);
}
