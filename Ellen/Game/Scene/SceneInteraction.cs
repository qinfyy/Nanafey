using Ellen.Database;
using Ellen.Proto;
using Ellen.Game.Inventory;
using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;
using ScenePropState = Ellen.Resources.Config.Scene.Models.PropState;

namespace Ellen.Game.Scene;

public sealed class SceneInteraction(SceneLogic scene)
{
    private Player Player => scene.Owner;
    private SceneData Data => scene.Data;
    public uint Interact(ulong runtime, uint entityId, uint interactId)
    {
        scene.ValidateMap(runtime);
        var entity = scene.Entities.Enumerate().FirstOrDefault(item => item.Entity.EntityId == entityId);
        if (entity.Prop is not { } prop) throw new PlayerActionException(1, "场景机关不存在。");
        var pos = entity.Entity.Motion.Pos;
        double dx = (double)pos.X - Data.PosX, dy = (double)pos.Y - Data.PosY, dz = (double)pos.Z - Data.PosZ;
        if (dx * dx + dy * dy + dz * dz > 10000d * 10000) throw new PlayerActionException(1, "距离机关过远。");
        var row = GameTableCatalog.Instance.GetTable<MazePropExcel>().GetData(prop.PropID);
        var interact = GameTableCatalog.Instance.GetTable<InteractConfigExcel>().GetData(interactId);
        uint current = entity.Entity.Prop.PropState, target = (uint)interact.TargetState;
        if (prop.ServerInteractVerificationIDList.Length > 0 || interact.IsEvent || prop.IsOverrideInitLevelGraph || prop.EventID != 0)
            throw new PlayerActionException(1, "该机关需要尚未接入的任务或事件执行器。");
        if ((uint)interact.SrcState != current || !row.PropStateList.Any(state => (uint)state == target)) throw new PlayerActionException(1, "机关状态不匹配。");
        var costs = InventoryLogic.Costs(interact.ItemCostList);
        if (interact.InteractCostType is InteractCostType.CostItem or InteractCostType.CheckItem) Player.Inventory.Check(costs);
        else if (costs.Count > 0) throw new InvalidDataException("机关消耗类型与材料列表不一致。");
        if (row.PropType == PropType.PROP_TREASURE_CHEST)
        {
            if (prop.ChestID == 0 || Data.OpenedChests.Contains(prop.ChestID) || current != (uint)ScenePropState.ChestClosed || target != (uint)ScenePropState.ChestUsed)
                throw new PlayerActionException(1, "宝箱不可开启。");
            GrantChest(prop.ChestID); Data.OpenedChests = [.. Data.OpenedChests, prop.ChestID];
        }
        else if (row.PropType == PropType.PROP_SPRING && prop.MappingInfoID != 0)
        {
            string key = SceneLogic.Key(scene.Entry, Data.DimensionId); var unlocked = Data.UnlockedTeleports.GetValueOrDefault(key, []);
            if (!unlocked.Contains(prop.MappingInfoID)) Data.UnlockedTeleports[key] = [.. unlocked, prop.MappingInfoID];
        }
        else if (row.PropType != PropType.PROP_ORDINARY || !string.IsNullOrEmpty(prop.InitLevelGraph) || prop.AnchorID != 0)
            throw new PlayerActionException(1, "该机关玩法尚未接入。");
        if (interact.InteractCostType == InteractCostType.CostItem) Player.Inventory.Spend(costs);
        Data.PropStates[SceneMap.PropKey(scene.Entry, Data.DimensionId, entity.Group, prop.ID)] = target; Player.MarkDirty(false);
        Player.Trigger(PlayerEventType.PropInteracted, checked((int)prop.PropID), checked((int)prop.ID));
        Player.Save();
        if (row.PropType == PropType.PROP_TREASURE_CHEST) Player.Send(CmdIds.OpenChestScNotify, new OpenChestScNotify { ChestId = prop.ChestID });
        return target;
    }
    private void GrantChest(uint chestId)
    {
        var chest = GameTableCatalog.Instance.GetTable<MazeChestExcel>().GetData(chestId);
        if (!chest.ChestType.Contains(ChestType.CHEST_TREASURE_NORMAl)) throw new PlayerActionException(1, "非普通宝箱奖励尚未接入。");
        int tier = chest.ChestType.Contains(ChestType.CHEST_HIGH_LEVEL) ? 2 : chest.ChestType.Contains(ChestType.CHEST_MIDDLE_LEVEL) ? 1 : 0;
        // 沿用 March7thHoney 的普通宝箱掉落规则；新世界及特殊宝箱留给对应掉落表实现。
        var worlds = new[] { ChestType.CHEST_WORLD_ZERO, ChestType.CHEST_WORLD_ONE, ChestType.CHEST_WORLD_TWO, ChestType.CHEST_WORLD_THREE, ChestType.CHEST_WORLD_FOUR };
        int world = Array.FindIndex(worlds, chest.ChestType.Contains);
        if (world < 0) throw new PlayerActionException(1, "该世界宝箱掉落尚未接入。");
        Player.Inventory.Grant(1, new uint[] { 5, 20, 40 }[tier]); Player.Inventory.Grant(2, new uint[] { 750, 3700, 6000 }[tier]);
        uint[][] currencies = [[10, 20, 50], [20, 40, 60], [5, 10, 20], [60, 90, 120], [60, 90, 120]];
        Player.Inventory.Grant((uint)(120000 + world), currencies[world][tier]);
        foreach (uint item in new uint[] { 212, 222, 232 }) Player.Inventory.Grant(item, (uint)Random.Shared.Next(3, 6));
    }
}
