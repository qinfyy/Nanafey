using Ellen.Proto;

namespace Ellen.Game.Inventory;

public sealed class InventoryConsumption(Player player)
{
    public void Check(ItemCostList? costs, uint equipmentTarget = 0, uint relicTarget = 0)
    {
        player.RequireLock();
        if (costs is null || costs.ItemList.Count is 0 or > 2000) throw new PlayerActionException(1, "消耗物品列表无效。");
        HashSet<uint> unique = []; Dictionary<uint, uint> materials = [];
        foreach (var cost in costs.ItemList)
        {
            switch (cost.ItemCase)
            {
                case ItemCost.ItemOneofCase.PileItem when cost.PileItem.ItemId != 0 && cost.PileItem.ItemNum > 0:
                    uint id = cost.PileItem.ItemId;
                    materials[id] = checked(materials.GetValueOrDefault(id) + cost.PileItem.ItemNum); break;
                case ItemCost.ItemOneofCase.EquipmentUniqueId:
                    var equipment = player.Inventory.GetEquipment(cost.EquipmentUniqueId);
                    if (equipment.UniqueId == equipmentTarget || equipment.AvatarId != 0 || equipment.Protected || !unique.Add(equipment.UniqueId))
                        throw new PlayerActionException(1, "光锥已装备、已锁定或重复选择。");
                    break;
                case ItemCost.ItemOneofCase.RelicUniqueId:
                    var relic = player.Inventory.Relics.Get(cost.RelicUniqueId);
                    if (relic.UniqueId == relicTarget || relic.AvatarId != 0 || relic.Protected || relic.ReforgeAffixes.Length > 0 || !unique.Add(relic.UniqueId))
                        throw new PlayerActionException(1, "遗器已装备、已锁定、待确认重掷或重复选择。");
                    break;
                default: throw new PlayerActionException(1, "消耗物品类型无效。");
            }
        }
        player.Inventory.Check(materials);
    }
    public void Consume(ItemCostList costs)
    {
        Check(costs);
        var materials = costs.ItemList.Where(item => item.ItemCase == ItemCost.ItemOneofCase.PileItem)
            .GroupBy(item => item.PileItem.ItemId).ToDictionary(group => group.Key, group => checked((uint)group.Sum(item => (long)item.PileItem.ItemNum)));
        player.Inventory.Spend(materials);
        foreach (var cost in costs.ItemList)
        {
            if (cost.ItemCase == ItemCost.ItemOneofCase.EquipmentUniqueId) player.SaveData.Inventory.Equipment.Remove(cost.EquipmentUniqueId);
            else if (cost.ItemCase == ItemCost.ItemOneofCase.RelicUniqueId) player.SaveData.Inventory.Relics.Remove(cost.RelicUniqueId);
        }
        player.MarkDirty();
    }
    public void SendRemoved(ItemCostList costs)
    {
        PlayerSyncScNotify sync = new();
        sync.DelEquipmentList.Add(costs.ItemList.Where(item => item.ItemCase == ItemCost.ItemOneofCase.EquipmentUniqueId).Select(item => item.EquipmentUniqueId));
        sync.DelRelicList.Add(costs.ItemList.Where(item => item.ItemCase == ItemCost.ItemOneofCase.RelicUniqueId).Select(item => item.RelicUniqueId));
        if (sync.DelEquipmentList.Count + sync.DelRelicList.Count > 0) player.Send(CmdIds.PlayerSyncScNotify, sync);
    }
}
