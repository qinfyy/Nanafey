using Ellen.Database;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game.Inventory;

public sealed class InventoryLogic(Player player) : PlayerLogicBase(player)
{
    internal Player Owner => Player;
    public RelicInventory Relics { get; } = new(player);
    public InventoryUnlocks Unlocks { get; } = new(player);
    public InventoryConsumption Consumption { get; } = new(player);
    public InventoryExchange Exchange { get; } = new(player);
    public InventoryItemUse ItemUse { get; } = new(player);
    private readonly Dictionary<InventoryTabType, InventoryTab> _tabs = new()
    {
        [InventoryTabType.Material] = new(player, InventoryTabType.Material, 2000),
        [InventoryTabType.Equipment] = new(player, InventoryTabType.Equipment, 1500),
        [InventoryTabType.Relic] = new(player, InventoryTabType.Relic, 2000)
    };
    public InventoryTab GetTab(InventoryTabType type) => _tabs.GetValueOrDefault(type) ?? throw new PlayerActionException(1, "该物品没有背包分类。");
    public override void OnLoad()
    {
        Player.RequireLock();
        uint maximum = Data.Equipment.Keys.Concat(Data.Relics.Keys).DefaultIfEmpty().Max();
        if (Data.Equipment.Keys.Intersect(Data.Relics.Keys).Any()) throw new InvalidDataException("库存存在重复实例编号。");
        if (Data.NextUniqueId <= maximum) { Data.NextUniqueId = checked(maximum + 1); Player.MarkDirty(false); }
        foreach (var item in Data.Equipment.Values)
            if (item.UniqueId == 0 || item.ItemId == 0)
                throw new InvalidDataException("光锥装备关系无效。");
    }
    internal void ReconcileEquipmentLinks()
    {
        Player.RequireLock();
        var previousEquipment = Player.SaveData.Avatars.ToDictionary(item => item.Key, item => item.Value.EquipmentId);
        bool changed = false;
        foreach (var avatar in Player.SaveData.Avatars.Values) avatar.EquipmentId = 0;

        foreach (var group in Data.Equipment.Values.Where(item => item.AvatarId != 0).GroupBy(item => item.AvatarId).ToArray())
        {
            AvatarData? avatar = Player.SaveData.Avatars.GetValueOrDefault(group.Key);
            var candidates = group.OrderByDescending(item => item.UniqueId == previousEquipment.GetValueOrDefault(group.Key)).ThenBy(item => item.UniqueId).ToArray();
            var selected = candidates.FirstOrDefault();
            if (avatar is null || GameTableCatalog.Instance.GetTable<EquipmentConfigExcel>().GetData(selected!.ItemId).AvatarBaseType !=
                GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetData(avatar.AvatarId).AvatarBaseType)
            {
                foreach (var item in candidates) { item.AvatarId = 0; changed = true; }
                continue;
            }

            avatar.EquipmentId = selected.UniqueId;
            foreach (var item in candidates.Skip(1)) { item.AvatarId = 0; changed = true; }
        }

        foreach (var avatar in Player.SaveData.Avatars.Values)
        {
            if (previousEquipment.GetValueOrDefault(avatar.AvatarId) != avatar.EquipmentId) changed = true;
            if (avatar.EquipmentId != 0 && (!Data.Equipment.TryGetValue(avatar.EquipmentId, out var equipment) || equipment.AvatarId != avatar.AvatarId))
            {
                avatar.EquipmentId = 0;
                changed = true;
            }
        }

        if (changed) Player.MarkDirty(false);
    }
    private InventoryData Data => Player.SaveData.Inventory;
    public uint Count(uint id) => id == 11 ? Player.SaveData.Profile.Stamina : Data.Items.GetValueOrDefault(id);
    public EquipmentData GetEquipment(uint id) => Data.Equipment.GetValueOrDefault(id) ?? throw new PlayerActionException(1, "光锥不存在。");
    public static Dictionary<uint, uint> Costs(IEnumerable<ItemCost> costs)
    {
        Dictionary<uint, uint> result = [];
        foreach (var cost in costs)
        {
            if (cost.ItemCase != ItemCost.ItemOneofCase.PileItem || cost.PileItem.ItemId == 0 || cost.PileItem.ItemNum == 0)
                throw new PlayerActionException(1, "消耗物品无效。");
            uint id = cost.PileItem.ItemId; result[id] = checked(result.GetValueOrDefault(id) + cost.PileItem.ItemNum);
        }
        if (result.Count > 64) throw new PlayerActionException(1, "消耗种类过多。");
        return result;
    }
    public static Dictionary<uint, uint> Costs(IEnumerable<ItemConfig> costs) => costs.GroupBy(item => item.ItemID)
        .ToDictionary(group => group.Key, group => checked((uint)group.Sum(item => (long)item.ItemNum)));
    public static void MatchCosts(Dictionary<uint, uint> provided, Dictionary<uint, uint> expected)
    {
        if (provided.Count != expected.Count || provided.Any(item => expected.GetValueOrDefault(item.Key) != item.Value))
            throw new PlayerActionException(1, "材料列表与策划消耗不一致。");
    }
    public void Spend(IReadOnlyDictionary<uint, uint> costs)
    {
        Player.RequireLock();
        if (costs.ContainsKey(11)) Player.Profile.RecoverStamina();
        Check(costs);
        foreach (var (id, count) in costs)
        {
            if (id == 11) Player.Profile.ConsumeStamina(count);
            else Data.Items[id] = Count(id) - count;
        }
        Player.MarkDirty();
    }
    public void Check(IReadOnlyDictionary<uint, uint> costs)
    {
        Player.RequireLock();
        foreach (var (id, count) in costs)
            if (id is 0 or 22 || Count(id) < count) throw new PlayerActionException(1, "资产不足或不能消耗。");
    }
    public uint ValidateGrant(uint id, uint count, uint level = 1, uint rank = 1, uint? promotion = null)
    {
        Player.RequireLock();
        if (count == 0) return 0;
        if (GameTableCatalog.Instance.GetTable<EquipmentConfigExcel>().GetRowById(id) is { } equipment)
        {
            var stages = GameTableCatalog.Instance.GetTable<EquipmentPromotionConfigExcel>().Rows.Where(item => item.EquipmentID == id).OrderBy(item => item.Promotion);
            var stage = promotion is { } p ? stages.FirstOrDefault(item => item.Promotion == p) : stages.FirstOrDefault(item => item.MaxLevel >= level);
            if (stage is null || level == 0 || level > stage.MaxLevel || rank < 1 || rank > equipment.MaxRank || count > 1500 - Data.Equipment.Count)
                throw new PlayerActionException(1, "光锥等级、突破、叠影或背包容量无效。");
            _ = checked(Data.NextUniqueId + count);
            return stage.Promotion;
        }
        if (GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetRowById(id) is not null) { Relics.ValidateGrant(id, count, level); return 0; }
        if (GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetRowById(id) is not null)
        {
            if (count != 1 || Player.SaveData.Avatars.ContainsKey(id)) throw new PlayerActionException(1, "重复角色转换尚未接入。");
            return 0;
        }
        var item = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(id);
        if (Unlocks.IsUnlock(item))
        {
            if (count != 1) throw new PlayerActionException(1, "解锁类物品一次只能发放一个。");
            return 0;
        }
        if (item.ItemMainType is ItemMainType.Equipment or ItemMainType.Relic or ItemMainType.AvatarCard or ItemMainType.Display or ItemMainType.Unknown or ItemMainType.Pet ||
            item.ItemSubType == ItemSubType.PlayerOutfit)
            throw new PlayerActionException(1, "该资产类型尚未接入。");
        uint next = checked(Count(id) + count);
        if (Count(id) == 0 && InventoryTab.ForItem(item.ItemMainType) == InventoryTabType.Material && !Unlocks.IsUnlock(item) && GetTab(InventoryTabType.Material).AvailableCapacity == 0)
            throw new PlayerActionException(1, "材料背包已满。");
        if (id is not (11 or 22) && !Unlocks.IsUnlock(item) && item.PileLimit > 0 && next > item.PileLimit)
            throw new PlayerActionException(1, $"物品 {id} 达到叠加上限。");
        return 0;
    }
    public void Grant(uint id, uint count, uint level = 1, uint rank = 1, uint? promotion = null)
    {
        uint stage = ValidateGrant(id, count, level, rank, promotion);
        if (count == 0) return;
        if (id == 11) { Player.Profile.AddStamina(count); return; }
        if (id == 22) { Player.Profile.AddExperience(count); return; }
        if (GameTableCatalog.Instance.GetTable<EquipmentConfigExcel>().GetRowById(id) is not null)
        {
            for (uint n = 0; n < count; n++)
            {
                uint unique = Data.NextUniqueId; Data.NextUniqueId = checked(unique + 1);
                Data.Equipment.Add(unique, new() { UniqueId = unique, ItemId = id, Rank = rank, Level = level, Promotion = stage });
            }
        }
        else if (GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetRowById(id) is not null) { Relics.Grant(id, count, level); return; }
        else if (GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetRowById(id) is not null)
        {
            Player.Characters.Add(id);
        }
        else
        {
            var item = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(id);
            if (Unlocks.IsUnlock(item)) Unlocks.Grant(id);
            else Data.Items[id] = item.PileLimit > 0 ? Math.Min(item.PileLimit, checked(Count(id) + count)) : checked(Count(id) + count);
        }
        Player.MarkDirty();
    }
    public void SetEquipped(uint equipmentId, uint avatarId)
    {
        GetEquipment(equipmentId).AvatarId = avatarId; Player.MarkDirty();
    }
    public ItemList GrantReward(uint rewardId, uint multiple = 1)
    {
        var row = GameTableCatalog.Instance.GetTable<RewardDataExcel>().GetData(rewardId);
        if (row.IsSpecial || multiple is 0 or > 1000) throw new PlayerActionException(1, "特殊奖励尚未接入。");
        ItemList response = new();
        void Add(uint id, uint num, uint level, uint rank)
        {
            if (id == 0 || num == 0) return;
            uint count = checked(num * multiple); Grant(id, count, Math.Max(1, level), Math.Max(1, rank));
            response.ItemList_.Add(new Item { ItemId = id, Num = count, Level = Math.Max(1, level), Rank = Math.Max(1, rank) });
        }
        Add(1, row.Hcoin, 1, 1);
        Add(row.ItemID_1, row.Count_1, row.Level_1, row.Rank_1); Add(row.ItemID_2, row.Count_2, row.Level_2, row.Rank_2);
        Add(row.ItemID_3, row.Count_3, row.Level_3, row.Rank_3); Add(row.ItemID_4, row.Count_4, row.Level_4, row.Rank_4);
        Add(row.ItemID_5, row.Count_5, row.Level_5, row.Rank_5); Add(row.ItemID_6, row.Count_6, row.Level_6, row.Rank_6);
        return response;
    }
    public ItemList Use(uint itemId, uint count, uint optionalReward)
        => ItemUse.Use(itemId, count, optionalReward, 0);
    public IEnumerable<Material> Materials() => Data.Items.OrderBy(item => item.Key)
        .Where(item => GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetRowById(item.Key) is not { } row || !Unlocks.IsUnlock(row))
        .Select(item => new Material { Tid = item.Key, Num = item.Value });
    public IEnumerable<PileItem> ExpUpEquipment(uint uniqueId, ItemCostList provided)
    {
        var equipment = GetEquipment(uniqueId); var row = GameTableCatalog.Instance.GetTable<EquipmentConfigExcel>().GetData(equipment.ItemId);
        var promotion = GameTableCatalog.Instance.GetTable<EquipmentPromotionConfigExcel>().GetData(equipment.ItemId * 10 + equipment.Promotion);
        if (provided is null || equipment.Level >= promotion.MaxLevel) throw new PlayerActionException(1, "光锥已达到当前等级上限。");
        var costs = Costs(provided.ItemList); if (costs.Count == 0) throw new PlayerActionException(1, "未选择经验材料。");
        ulong added = 0, money = 0;
        foreach (var (id, count) in costs)
        {
            var item = GameTableCatalog.Instance.GetTable<EquipmentExpItemConfigExcel>().GetData(id);
            added = checked(added + (ulong)item.ExpProvide * count); money = checked(money + (ulong)item.CoinCost * count);
        }
        uint level = equipment.Level; ulong exp = equipment.Exp + added;
        while (level < promotion.MaxLevel)
        {
            uint required = GameTableCatalog.Instance.GetTable<EquipmentExpTypeExcel>().GetData(row.ExpType * 100 + level).Exp;
            if (required == 0) throw new InvalidDataException("光锥升级经验为零。");
            if (exp < required) break;
            exp -= required; level++;
        }
        costs[2] = checked(costs.GetValueOrDefault(2u) + (uint)money); Spend(costs);
        equipment.Level = level; equipment.Exp = level == promotion.MaxLevel ? 0 : checked((uint)exp);
        List<PileItem> returned = [];
        if (level == promotion.MaxLevel)
            foreach (var item in GameTableCatalog.Instance.GetTable<EquipmentExpItemConfigExcel>().Rows.Where(item => item.ExpProvide > 0).OrderByDescending(item => item.ExpProvide))
            {
                uint count = checked((uint)(exp / item.ExpProvide)); if (count == 0) continue;
                Grant(item.ItemID, count); exp -= (ulong)count * item.ExpProvide; returned.Add(new PileItem { ItemId = item.ItemID, ItemNum = count });
            }
        Player.MarkDirty(); return returned;
    }
    public void PromoteEquipment(uint uniqueId, ItemCostList provided)
    {
        var equipment = GetEquipment(uniqueId); var row = GameTableCatalog.Instance.GetTable<EquipmentConfigExcel>().GetData(equipment.ItemId);
        var promotion = GameTableCatalog.Instance.GetTable<EquipmentPromotionConfigExcel>().GetData(equipment.ItemId * 10 + equipment.Promotion);
        if (provided is null || equipment.Promotion >= row.MaxPromotion || equipment.Level < promotion.MaxLevel ||
            Player.SaveData.Profile.Level < promotion.PlayerLevelRequire || Player.SaveData.Profile.WorldLevel < promotion.WorldLevelRequire)
            throw new PlayerActionException(1, "尚未达到光锥突破条件。");
        GameTableCatalog.Instance.GetTable<EquipmentPromotionConfigExcel>().GetData(equipment.ItemId * 10 + equipment.Promotion + 1);
        var costs = Costs(promotion.PromotionCostList); MatchCosts(Costs(provided.ItemList), costs); Spend(costs); equipment.Promotion++; Player.MarkDirty();
    }
    public void RankUpEquipment(uint uniqueId, ItemCostList provided)
    {
        var equipment = GetEquipment(uniqueId); var row = GameTableCatalog.Instance.GetTable<EquipmentConfigExcel>().GetData(equipment.ItemId);
        if (provided is null || provided.ItemList.Count is 0 or > 16) throw new PlayerActionException(1, "叠影材料无效。");
        List<uint> deleted = []; Dictionary<uint, uint> materials = []; uint rank = equipment.Rank;
        foreach (var cost in provided.ItemList)
        {
            if (cost.ItemCase == ItemCost.ItemOneofCase.EquipmentUniqueId)
            {
                var source = GetEquipment(cost.EquipmentUniqueId);
                if (source.UniqueId == uniqueId || source.AvatarId != 0 || source.Protected || deleted.Contains(source.UniqueId) ||
                    source.ItemId != equipment.ItemId && !row.RankUpCostList.Contains(source.ItemId)) throw new PlayerActionException(1, "光锥不能用于叠影。");
                rank = checked(rank + source.Rank); deleted.Add(source.UniqueId);
            }
            else if (cost.ItemCase == ItemCost.ItemOneofCase.PileItem && row.RankUpCostList.Contains(cost.PileItem.ItemId) && cost.PileItem.ItemNum > 0)
            {
                uint id = cost.PileItem.ItemId; materials[id] = checked(materials.GetValueOrDefault(id) + cost.PileItem.ItemNum); rank = checked(rank + cost.PileItem.ItemNum);
            }
            else throw new PlayerActionException(1, "叠影材料类型无效。");
        }
        if (rank > row.MaxRank || rank <= equipment.Rank) throw new PlayerActionException(1, "叠影将超过等级上限。");
        Spend(materials); foreach (uint id in deleted) Data.Equipment.Remove(id); equipment.Rank = rank; Player.MarkDirty();
        if (deleted.Count > 0) { PlayerSyncScNotify notification = new(); notification.DelEquipmentList.Add(deleted); Player.Send(CmdIds.PlayerSyncScNotify, notification); }
    }
    public void EquipRelic(uint avatarId, IEnumerable<RelicParam> parameters) => Relics.Equip(avatarId, parameters);
    public void UnequipRelic(uint avatarId, IEnumerable<uint> slots) => Relics.Unequip(avatarId, slots);
    public void LockRelics(IEnumerable<uint> ids, bool value) => Relics.Lock(ids, value);
    public void DiscardRelics(IEnumerable<uint> ids, bool value) => Relics.Discard(ids, value);
    public void ReforgeRelic(uint id, uint blocked) => Relics.Reforge(id, blocked);
    public void ConfirmReforgeRelic(uint id, bool useOld) => Relics.ConfirmReforge(id, useOld);
    public void LockEquipment(IEnumerable<uint> ids, bool isProtected)
    {
        var items = ids.Distinct().Select(GetEquipment).ToArray();
        foreach (var item in items) item.Protected = isProtected; Player.MarkDirty();
    }
    public IEnumerable<Equipment> Equipment() => Data.Equipment.Values.OrderBy(item => item.UniqueId).Select(item => new Equipment
    {
        UniqueId = item.UniqueId, Tid = item.ItemId, EquipAvatarId = item.AvatarId, Level = item.Level, Exp = item.Exp,
        Promotion = item.Promotion, Rank = item.Rank, IsProtected = item.Protected
    });
}
