using Ellen.Configuration;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game.Inventory;

public sealed class InventoryExchange(Player player)
{
    public ItemList Sell(ItemCostList costs, bool toMaterial)
    {
        player.RequireLock(); player.Inventory.Consumption.Check(costs);
        Dictionary<uint, uint> rewards = [];
        void Add(uint id, ulong count) { if (count > 0) rewards[id] = checked(rewards.GetValueOrDefault(id) + (uint)count); }
        foreach (var cost in costs.ItemList)
        {
            uint id = cost.ItemCase switch
            {
                ItemCost.ItemOneofCase.PileItem => cost.PileItem.ItemId,
                ItemCost.ItemOneofCase.EquipmentUniqueId => player.Inventory.GetEquipment(cost.EquipmentUniqueId).ItemId,
                ItemCost.ItemOneofCase.RelicUniqueId => player.Inventory.Relics.Get(cost.RelicUniqueId).ItemId,
                _ => throw new PlayerActionException(1, "分解物品无效。")
            };
            var row = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(id);
            if (row.SellType != ItemSellType.Sell || player.Inventory.Unlocks.IsUnlock(row)) throw new PlayerActionException(1, $"物品 {id} 不可出售或分解。");
            uint count = cost.ItemCase == ItemCost.ItemOneofCase.PileItem ? cost.PileItem.ItemNum : 1;
            if (cost.ItemCase == ItemCost.ItemOneofCase.RelicUniqueId && row.Rarity == ItemRarity.SuperRare && !toMaterial)
            {
                ulong exp = player.Inventory.Relics.TotalExperience(player.Inventory.Relics.Get(cost.RelicUniqueId));
                Add(235, checked(10 + exp * 5144 / 1000000));
            }
            else
            {
                foreach (var item in row.ReturnItemIDList) Add(item.ItemID, checked((ulong)item.ItemNum * count));
                if (cost.ItemCase == ItemCost.ItemOneofCase.RelicUniqueId)
                {
                    ulong exp = player.Inventory.Relics.TotalExperience(player.Inventory.Relics.Get(cost.RelicUniqueId)) * 4 / 5;
                    Add(2, exp * 3 / 2); Add(232, exp / 500); Add(231, exp % 500 / 100);
                }
            }
        }
        ValidateRewards(rewards);
        player.Inventory.Consumption.Consume(costs);
        var result = GrantRewards(rewards); player.Save(); player.Inventory.Consumption.SendRemoved(costs); return result;
    }
    public void Destroy(uint id, uint count)
    {
        player.RequireLock(); var row = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(id);
        if (count == 0 || row.SellType != ItemSellType.Destroy || row.ItemMainType is ItemMainType.Equipment or ItemMainType.Relic || player.Inventory.Unlocks.IsUnlock(row))
            throw new PlayerActionException(1, "该物品不可销毁。");
        player.Inventory.Spend(new Dictionary<uint, uint> { [id] = count });
    }
    private (ItemComposeConfigRow Row, uint Used, int Period) CheckCompose(uint id, uint count)
    {
        var row = GameTableCatalog.Instance.GetTable<ItemComposeConfigExcel>().GetData(id);
        if (count is 0 or > 2000 || row.MaxCount > 0 && count > row.MaxCount || player.SaveData.Profile.WorldLevel < row.WorldLevelRequire)
            throw new PlayerActionException(1, "合成数量或均衡等级无效。");
        if (row.FormulaRequire != 0 && !player.SaveData.Inventory.Formulas.Contains(id)) throw new PlayerActionException(1, "尚未解锁该配方。");
        int day = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, Config.Server.TimeZone)).DayNumber;
        int period = row.LimitType switch
        {
            ItemComposeLimitType.Daily => day,
            ItemComposeLimitType.Weekly => day / 7,
            ItemComposeLimitType.Monthly => DateOnly.FromDayNumber(day).Year * 12 + DateOnly.FromDayNumber(day).Month,
            ItemComposeLimitType.ModuleId => throw new PlayerActionException(1, "该活动配方需要对应玩法状态。"),
            _ => 0
        };
        uint used = player.SaveData.Inventory.ComposePeriods.GetValueOrDefault(id) == period ? player.SaveData.Inventory.ComposeCounts.GetValueOrDefault(id) : 0;
        if (row.LimitValue > 0 && (ulong)used + count > row.LimitValue) throw new PlayerActionException(1, "本期合成次数已达到上限。");
        return (row, used, period);
    }
    private void FinishCompose(uint id, uint count, uint used, int period)
    {
        player.SaveData.Inventory.ComposeCounts[id] = checked(used + count); player.SaveData.Inventory.ComposePeriods[id] = period; player.MarkDirty();
    }
    public ItemList Compose(ComposeItemCsReq request)
    {
        player.RequireLock(); var (row, used, period) = CheckCompose(request.ComposeId, request.Count);
        if (request.ConvertItemList?.ItemList.Count > 0) throw new PlayerActionException(1, "请先单独合成缺少的材料。");
        Dictionary<uint, uint> costs;
        if (row.FormulaType == FormulaType.Normal)
        {
            costs = InventoryLogic.Costs(row.MaterialCost).ToDictionary(item => item.Key, item => checked(item.Value * request.Count));
            if (request.ComposeItemList?.ItemList.Count > 0) InventoryLogic.MatchCosts(InventoryLogic.Costs(request.ComposeItemList.ItemList), costs);
        }
        else if (row.FormulaType == FormulaType.Sepcial)
        {
            if (request.ComposeItemList is null) throw new PlayerActionException(1, "未选择转换材料。");
            costs = InventoryLogic.Costs(request.ComposeItemList.ItemList);
            if (costs.Keys.Any(id => !row.SpecialMaterialCost.Contains(id)) || costs.Values.Sum(value => (long)value) != (long)row.SpecialMaterialCostNumber * request.Count)
                throw new PlayerActionException(1, "转换材料与配方不符。");
        }
        else throw new PlayerActionException(1, "该配方需要使用定向遗器合成。");
        if (row.CoinCost > 0) costs[2] = checked(costs.GetValueOrDefault(2u) + row.CoinCost * request.Count);
        Dictionary<uint, uint> rewards = new() { [row.ItemID] = request.Count };
        player.Inventory.Check(costs); ValidateRewards(rewards);
        player.Inventory.Spend(costs); var result = GrantRewards(rewards); FinishCompose(row.ID, request.Count, used, period); return result;
    }
    public ItemList ComposeRelic(ComposeSelectedRelicCsReq request)
    {
        player.RequireLock(); var (row, used, period) = CheckCompose(request.ComposeId, request.Count);
        if (row.FormulaType != FormulaType.SelectedRelic || !row.RelicList.Contains(request.ComposeRelicId)) throw new PlayerActionException(1, "遗器不属于该配方。");
        var relic = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(request.ComposeRelicId);
        var subs = request.SubAffixIdList.ToArray();
        player.Inventory.Relics.ValidateGrant(request.ComposeRelicId, request.Count, 0);
        player.Inventory.Relics.ValidateAffixes(request.ComposeRelicId, request.MainAffixId, subs);
        Dictionary<uint, uint> mainCost = [], subCost = [];
        if (request.MainAffixId > 0)
            foreach (uint id in row.SpecialMaterialCost) mainCost[id] = checked(mainCost.GetValueOrDefault(id) + request.Count);
        if (subs.Length > 0) subCost[237] = checked((subs.Length == 1 ? 1u : 4u) * request.Count);
        if (request.MainAffixSpecialMaterialCost is not null) InventoryLogic.MatchCosts(InventoryLogic.Costs(request.MainAffixSpecialMaterialCost.ItemList), mainCost);
        if (request.SubAffixSpecialMaterialCost is not null) InventoryLogic.MatchCosts(InventoryLogic.Costs(request.SubAffixSpecialMaterialCost.ItemList), subCost);
        var costs = InventoryLogic.Costs(row.MaterialCost).ToDictionary(item => item.Key, item => checked(item.Value * request.Count));
        foreach (var cost in mainCost.Concat(subCost)) costs[cost.Key] = checked(costs.GetValueOrDefault(cost.Key) + cost.Value);
        if (row.CoinCost > 0) costs[2] = checked(costs.GetValueOrDefault(2u) + row.CoinCost * request.Count);
        player.Inventory.Check(costs); player.Inventory.Spend(costs);
        player.Inventory.Relics.Grant(request.ComposeRelicId, request.Count, 0, request.MainAffixId, subs);
        FinishCompose(row.ID, request.Count, used, period);
        ItemList result = new(); result.ItemList_.Add(new Item { ItemId = request.ComposeRelicId, Num = request.Count, MainAffixId = request.MainAffixId }); return result;
    }
    internal void ValidateRewards(IReadOnlyDictionary<uint, uint> rewards)
    {
        foreach (var item in rewards) player.Inventory.ValidateGrant(item.Key, item.Value);
        ulong cones = 0, relics = 0; int materials = 0;
        foreach (var item in rewards.Where(item => item.Value > 0))
        {
            var row = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(item.Key);
            if (row.ItemMainType == ItemMainType.Equipment) cones += item.Value;
            else if (row.ItemMainType == ItemMainType.Relic) relics += item.Value;
            else if (InventoryTab.ForItem(row.ItemMainType) == InventoryTabType.Material && !player.Inventory.Unlocks.IsUnlock(row) && player.Inventory.Count(item.Key) == 0) materials++;
        }
        if (cones > (ulong)player.Inventory.GetTab(InventoryTabType.Equipment).AvailableCapacity || relics > (ulong)player.Inventory.GetTab(InventoryTabType.Relic).AvailableCapacity ||
            materials > player.Inventory.GetTab(InventoryTabType.Material).AvailableCapacity) throw new PlayerActionException(1, "背包容量不足。");
        _ = checked(player.SaveData.Inventory.NextUniqueId + (uint)(cones + relics));
    }
    internal ItemList GrantRewards(IReadOnlyDictionary<uint, uint> rewards)
    {
        ItemList result = new();
        foreach (var (id, count) in rewards)
        {
            if (count == 0) continue;
            player.Inventory.Grant(id, count); result.ItemList_.Add(new Item { ItemId = id, Num = count });
        }
        return result;
    }
}
