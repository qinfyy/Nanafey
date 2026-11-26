using Ellen.Proto;
using Ellen.Resources.Config.Scene;
using Ellen.Resources.Config.Scene.Models;

namespace Ellen.Game.Scene;

public sealed class SceneEntities(SceneLogic scene)
{
    internal static uint ActorEntityId(uint slot) => 0x10000000 + slot;
    public uint LeaderEntityId => ActorEntityId(scene.Owner.Lineups.Current.LeaderSlot);
    public void SyncLineup(IReadOnlyDictionary<uint, uint> previous)
    {
        scene.Owner.RequireLock();
        var current = scene.Owner.Lineups.Current.Slots;
        SceneGroupRefreshInfo group = new() { GroupId = 0, GroupRefreshType = (SceneGroupRefreshType)3 };
        foreach (var (slot, id) in previous.OrderBy(item => item.Key))
            if (!current.TryGetValue(slot, out uint avatar) || avatar != id)
                group.RefreshEntity.Add(new SceneEntityRefreshInfo { DelEntity = ActorEntityId(slot) });
        foreach (var (slot, id) in current.OrderBy(item => item.Key))
            if (!previous.TryGetValue(slot, out uint avatar) || avatar != id)
                group.RefreshEntity.Add(new SceneEntityRefreshInfo { AddEntity = Actor(slot, id) });
        if (group.RefreshEntity.Count == 0) return;
        SceneGroupRefreshScNotify notification = new() { FloorId = scene.Entry.FloorID, DimensionId = scene.Data.DimensionId };
        notification.GroupRefreshList.Add(group); scene.Owner.Send(CmdIds.SceneGroupRefreshScNotify, notification);
    }
    private SceneEntityInfo Actor(uint slot, uint id) => new() { EntityId = ActorEntityId(slot), Motion = scene.PlayerMotion(),
        Actor = new SceneActorInfo { BaseAvatarId = scene.Owner.Characters.BaseId(id), Uid = scene.Owner.Uid, AvatarType = (AvatarType)3 } };
    internal IEnumerable<(SceneEntityInfo Entity, SceneGroup Group, LevelPropInfo? Prop)> Enumerate()
    {
        uint entityId = 1;
        var entry = scene.Entry; uint dimension = scene.Data.DimensionId;
        foreach (var group in SceneLogic.Floor(entry).GetDimensionGroups(dimension).OrderBy(group => group.InstanceIndex))
        {
            bool visible = scene.Groups.ShouldLoad(entry, dimension, group) && (group.Common?.LoadSide ?? group.Info.LoadSide) == LevelGroupLoadSide.Server;
            foreach (var prop in group.Info.PropList.OrderBy(prop => prop.ID))
            {
                uint id = entityId++;
                if (!visible || prop.IsDelete || prop.IsClientOnly || !prop.LoadOnInitial) continue;
                yield return (new SceneEntityInfo { EntityId = id, GroupId = group.Instance.ID, InstId = prop.ID, Motion = SceneLogic.Transform(group, prop),
                    Prop = new ScenePropInfo { PropId = prop.PropID, PropState = scene.Map.PropState(entry, dimension, group, prop) } }, group, prop);
            }
            foreach (var npc in group.Info.NPCList.OrderBy(npc => npc.ID))
            {
                uint id = entityId++;
                if (!visible || npc.IsDelete || npc.IsClientOnly || !npc.LoadOnInitial) continue;
                yield return (new SceneEntityInfo { EntityId = id, GroupId = group.Instance.ID, InstId = npc.ID, Motion = SceneLogic.Transform(group, npc),
                    Npc = new SceneNpcInfo { NpcId = npc.NPCID } }, group, null);
            }
            foreach (var monster in group.Info.MonsterList.OrderBy(monster => monster.ID))
            {
                uint id = entityId++;
                if (!visible || monster.IsDelete || monster.IsClientOnly || !monster.LoadOnInitial) continue;
                yield return (new SceneEntityInfo { EntityId = id, GroupId = group.Instance.ID, InstId = monster.ID, Motion = SceneLogic.Transform(group, monster),
                    NpcMonster = new SceneNpcMonsterInfo { MonsterId = monster.NPCMonsterID, EventId = monster.EventID, WorldLevel = scene.Owner.SaveData.Profile.WorldLevel } }, group, null);
            }
        }
    }
    public IEnumerable<SceneEntityGroupInfo> BuildGroups()
    {
        SceneEntityGroupInfo playerGroup = new();
        foreach (var (slot, id) in scene.Owner.Lineups.Current.Slots.OrderBy(item => item.Key))
            playerGroup.EntityList.Add(Actor(slot, id));
        yield return playerGroup;
        var entities = Enumerate().ToLookup(item => item.Group.InstanceIndex);
        foreach (var instance in SceneLogic.Floor(scene.Entry).GetDimensionGroups(scene.Data.DimensionId)
            .Where(group => scene.Groups.ShouldLoad(scene.Entry, scene.Data.DimensionId, group)).OrderBy(group => group.InstanceIndex))
        {
            SceneEntityGroupInfo group = new() { GroupId = instance.Instance.ID };
            foreach (var property in instance.Info.GroupPropertyMap.Values.Where(property => property.Side == GroupPropertySide.ServerClient))
                group.PropertyMap.Add(property.Name, scene.Administration.GroupProperty(scene.Entry, scene.Data.DimensionId, instance, property.Name, property.DefaultValue));
            group.EntityList.Add(entities[instance.InstanceIndex].Select(item => item.Entity));
            yield return group;
        }
    }
}
