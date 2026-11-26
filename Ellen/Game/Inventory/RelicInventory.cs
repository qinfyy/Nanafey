using Ellen.Database;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Tables;

namespace Ellen.Game.Inventory;

public sealed class RelicInventory(Player player)
{
    public RelicData Get(uint id) => player.SaveData.Inventory.Relics.GetValueOrDefault(id) ?? throw new PlayerActionException(1, "遗器不存在。");
    public void ValidateAffixes(uint id, uint main, IReadOnlyList<uint> subs)
    {
        var row = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(id);
        var subRows = GameTableCatalog.Instance.GetTable<RelicSubAffixConfigExcel>().Rows.Where(item => item.GroupID == row.SubAffixGroup).ToArray();
        if (subs.Count > 2 || subs.Distinct().Count() != subs.Count || subs.Any(id => subRows.All(item => item.AffixID != id)))
            throw new PlayerActionException(1, "指定副词条无效。");
        if (!GameTableCatalog.Instance.GetTable<RelicMainAffixConfigExcel>().Rows.Any(item => item.GroupID == row.MainAffixGroup &&
            (main == 0 || item.AffixID == main) && subs.All(id => subRows.First(sub => sub.AffixID == id).Property != item.Property)))
            throw new PlayerActionException(1, "主词条无效或与副词条冲突。");
    }
    public void ValidateGrant(uint id, uint count, uint level)
    {
        player.RequireLock();
        var row = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(id);
        if (level > row.MaxLevel || count > 2000 - player.SaveData.Inventory.Relics.Count) throw new PlayerActionException(1, "遗器等级或背包容量无效。");
        if (!GameTableCatalog.Instance.GetTable<RelicMainAffixConfigExcel>().Rows.Any(item => item.GroupID == row.MainAffixGroup))
            throw new PlayerActionException(1, $"遗器 {id} 缺少主词条配置。");
        _ = checked(player.SaveData.Inventory.NextUniqueId + count);
    }
    public void Grant(uint id, uint count, uint level, uint mainAffix = 0, IReadOnlyList<uint>? forcedSubs = null)
    {
        ValidateGrant(id, count, level);
        var row = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(id);
        var mains = GameTableCatalog.Instance.GetTable<RelicMainAffixConfigExcel>().Rows.Where(item => item.GroupID == row.MainAffixGroup).ToArray();
        var subs = GameTableCatalog.Instance.GetTable<RelicSubAffixConfigExcel>().Rows.Where(item => item.GroupID == row.SubAffixGroup).ToArray();
        var requested = (forcedSubs ?? []).ToArray();
        if (requested.Length > 2 || requested.Distinct().Count() != requested.Length || requested.Any(id => subs.All(item => item.AffixID != id)))
            throw new PlayerActionException(1, "指定副词条无效。");
        mains = mains.Where(item => (mainAffix == 0 || item.AffixID == mainAffix) &&
            requested.All(id => subs.First(sub => sub.AffixID == id).Property != item.Property)).ToArray();
        if (mains.Length == 0) throw new PlayerActionException(1, "主词条无效或与副词条冲突。");
        for (uint n = 0; n < count; n++)
        {
            var main = mains[Random.Shared.Next(mains.Length)];
            List<RelicAffixData> affixes = [];
            foreach (uint idSub in requested)
            {
                var sub = subs.First(item => item.AffixID == idSub);
                affixes.Add(new() { Id = idSub, Count = 1, Step = (uint)Random.Shared.Next(checked((int)sub.StepNum + 1)) });
            }
            int rolls = Math.Max(0, (int)row.Rarity - 2) + Random.Shared.Next(2) + (int)level / 3;
            for (int roll = affixes.Count; roll < rolls; roll++)
            {
                var available = subs.Where(item => item.Property != main.Property && affixes.All(existing => existing.Id != item.AffixID)).ToArray();
                if (affixes.Count < 4 && available.Length > 0)
                {
                    var sub = available[Random.Shared.Next(available.Length)];
                    affixes.Add(new() { Id = sub.AffixID, Count = 1, Step = (uint)Random.Shared.Next(checked((int)sub.StepNum + 1)) });
                }
                else if (affixes.Count > 0)
                {
                    var affix = affixes[Random.Shared.Next(affixes.Count)];
                    var sub = subs.First(item => item.AffixID == affix.Id);
                    affix.Count++; affix.Step += (uint)Random.Shared.Next(checked((int)sub.StepNum + 1));
                }
            }
            uint unique = player.SaveData.Inventory.NextUniqueId++;
            player.SaveData.Inventory.Relics.Add(unique, new() { UniqueId = unique, ItemId = id, Level = level,
                MainAffixId = main.AffixID, SubAffixes = affixes.OrderBy(item => item.Id).ToArray() });
        }
        player.MarkDirty();
    }
    public IEnumerable<EquipRelic> Equipped(uint avatarId) => player.SaveData.Inventory.Relics.Values.Where(item => item.AvatarId == avatarId)
        .Select(item => new EquipRelic { RelicUniqueId = item.UniqueId, Type = (uint)GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(item.ItemId).Type });
    public void Equip(uint avatarId, IEnumerable<RelicParam> parameters)
    {
        player.RequireLock(); avatarId = player.Characters.Equippable(avatarId).AvatarId;
        var requested = parameters.ToArray();
        if (requested.Length is < 1 or > 6 || requested.Select(item => item.RelicSlot).Distinct().Count() != requested.Length ||
            requested.Select(item => item.RelicUniqueId).Distinct().Count() != requested.Length) throw new PlayerActionException(1, "遗器装备列表无效。");
        foreach (var parameter in requested)
        {
            var relic = Get(parameter.RelicUniqueId);
            if ((uint)GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(relic.ItemId).Type != parameter.RelicSlot)
                throw new PlayerActionException(1, "遗器部位不匹配。");
        }
        foreach (var parameter in requested)
        {
            var relic = Get(parameter.RelicUniqueId); uint type = (uint)GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(relic.ItemId).Type;
            var targetSlot = player.SaveData.Inventory.Relics.Values.FirstOrDefault(item => item.AvatarId == avatarId &&
                (uint)GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(item.ItemId).Type == type);
            uint previousAvatar = relic.AvatarId;
            if (previousAvatar != 0 && previousAvatar != avatarId && targetSlot is not null) targetSlot.AvatarId = previousAvatar;
            else if (targetSlot is not null && targetSlot.UniqueId != relic.UniqueId) targetSlot.AvatarId = 0;
            relic.AvatarId = avatarId;
        }
        player.MarkDirty();
    }
    public void Unequip(uint avatarId, IEnumerable<uint> slots)
    {
        player.RequireLock(); avatarId = player.Characters.Equippable(avatarId).AvatarId; var requested = slots.ToHashSet();
        if (requested.Count == 0 || requested.Any(slot => slot is < 1 or > 6)) throw new PlayerActionException(1, "遗器部位无效。");
        foreach (var relic in player.SaveData.Inventory.Relics.Values.Where(item => item.AvatarId == avatarId &&
            requested.Contains((uint)GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(item.ItemId).Type))) relic.AvatarId = 0;
        player.MarkDirty();
    }
    public void Lock(IEnumerable<uint> ids, bool value)
    {
        player.RequireLock(); var items = ids.Distinct().Select(Get).ToArray();
        foreach (var relic in items) { relic.Protected = value; if (value) relic.Discarded = false; }
        player.MarkDirty();
    }
    public void Discard(IEnumerable<uint> ids, bool value)
    {
        player.RequireLock(); var items = ids.Distinct().Select(Get).ToArray();
        if (value && items.Any(item => item.Protected)) throw new PlayerActionException(1, "锁定的遗器不能标记为弃置。");
        foreach (var relic in items) relic.Discarded = value;
        player.MarkDirty();
    }
    internal ulong TotalExperience(RelicData relic)
    {
        var row = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(relic.ItemId); ulong result = relic.Exp;
        for (uint level = 0; level < relic.Level; level++) result += GameTableCatalog.Instance.GetTable<RelicExpTypeExcel>().GetData(row.ExpType * 100 + level).Exp;
        return result;
    }
    internal void RollUpgrades(RelicData relic, uint count)
    {
        var row = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(relic.ItemId);
        var main = GameTableCatalog.Instance.GetTable<RelicMainAffixConfigExcel>().GetData(row.MainAffixGroup * 100 + relic.MainAffixId);
        var subs = GameTableCatalog.Instance.GetTable<RelicSubAffixConfigExcel>().Rows.Where(item => item.GroupID == row.SubAffixGroup).ToArray();
        var affixes = relic.SubAffixes.ToList();
        for (uint n = 0; n < count; n++)
        {
            var available = subs.Where(item => item.Property != main.Property && affixes.All(existing => existing.Id != item.AffixID)).ToArray();
            if (affixes.Count < 4 && available.Length > 0)
            {
                var sub = available[Random.Shared.Next(available.Length)];
                affixes.Add(new() { Id = sub.AffixID, Count = 1, Step = (uint)Random.Shared.Next(checked((int)sub.StepNum + 1)) });
            }
            else if (affixes.Count > 0)
            {
                var affix = affixes[Random.Shared.Next(affixes.Count)];
                affix.Count++; affix.Step += (uint)Random.Shared.Next(checked((int)subs.First(item => item.AffixID == affix.Id).StepNum + 1));
            }
        }
        relic.SubAffixes = affixes.OrderBy(item => item.Id).ToArray();
    }
    public IEnumerable<PileItem> ExpUp(uint uniqueId, ItemCostList costs)
    {
        player.RequireLock(); var relic = Get(uniqueId); var row = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(relic.ItemId);
        if (relic.Level >= row.MaxLevel || relic.ReforgeAffixes.Length > 0) throw new PlayerActionException(1, "遗器已满级或正在重掷。");
        player.Inventory.Consumption.Check(costs, relicTarget: uniqueId);
        ulong added = 0, money = 0;
        foreach (var cost in costs.ItemList)
        {
            if (cost.ItemCase == ItemCost.ItemOneofCase.PileItem)
            {
                var item = GameTableCatalog.Instance.GetTable<RelicExpItemExcel>().GetData(cost.PileItem.ItemId);
                added = checked(added + (ulong)item.ExpProvide * cost.PileItem.ItemNum); money = checked(money + (ulong)item.CoinCost * cost.PileItem.ItemNum);
            }
            else if (cost.ItemCase == ItemCost.ItemOneofCase.RelicUniqueId)
            {
                var source = Get(cost.RelicUniqueId); var config = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(source.ItemId);
                added = checked(added + config.ExpProvide + TotalExperience(source) * 4 / 5); money = checked(money + config.CoinCost);
            }
            else throw new PlayerActionException(1, "只能使用遗器或遗器经验材料。");
        }
        if (added == 0) throw new PlayerActionException(1, "经验材料无效。");
        uint level = relic.Level; ulong exp = checked(relic.Exp + added);
        while (level < row.MaxLevel)
        {
            uint required = GameTableCatalog.Instance.GetTable<RelicExpTypeExcel>().GetData(row.ExpType * 100 + level).Exp;
            if (required == 0) throw new InvalidDataException("遗器经验配置为零。");
            if (exp < required) break;
            exp -= required; level++;
        }
        ItemCostList payment = new(); payment.ItemList.Add(costs.ItemList);
        if (money > 0) payment.ItemList.Add(new ItemCost { PileItem = new PileItem { ItemId = 2, ItemNum = checked((uint)money) } });
        player.Inventory.Consumption.Check(payment, relicTarget: uniqueId);
        var returned = InventoryExperience.RelicRefund(level == row.MaxLevel ? exp : 0);
        foreach (var item in returned) player.Inventory.ValidateGrant(item.ItemId, item.ItemNum);
        player.Inventory.Consumption.Consume(payment);
        RollUpgrades(relic, level / 3 - relic.Level / 3); relic.Level = level; relic.Exp = level == row.MaxLevel ? 0 : checked((uint)exp);
        foreach (var item in returned) player.Inventory.Grant(item.ItemId, item.ItemNum);
        player.MarkDirty(); player.Save(); player.Inventory.Consumption.SendRemoved(payment);
        return returned;
    }
    public void Reforge(uint id, uint blocked)
    {
        player.RequireLock(); var relic = Get(id); var row = GameTableCatalog.Instance.GetTable<RelicConfigExcel>().GetData(relic.ItemId);
        if ((int)row.Rarity != 5 || relic.Level != row.MaxLevel || relic.SubAffixes.Length != 4 || relic.ReforgeAffixes.Length > 0 ||
            blocked != 0 && relic.SubAffixes.All(item => item.Id != blocked)) throw new PlayerActionException(1, "遗器不满足重掷条件。");
        Dictionary<uint, uint> cost = new() { [238] = 1 }; if (blocked != 0) cost[239] = 1;
        player.Inventory.Check(cost);
        var preview = relic.SubAffixes.Select(item => new RelicAffixData { Id = item.Id, Count = item.Count, Step = item.Step }).ToArray();
        uint upgrades = 0;
        foreach (var affix in preview.Where(item => item.Id != blocked))
        {
            upgrades += affix.Count - 1; affix.Count = 1;
            var config = GameTableCatalog.Instance.GetTable<RelicSubAffixConfigExcel>().GetData(row.SubAffixGroup * 100 + affix.Id);
            affix.Step = (uint)Random.Shared.Next(checked((int)config.StepNum + 1));
        }
        var candidates = preview.Where(item => item.Id != blocked).ToArray();
        for (uint n = 0; n < upgrades; n++)
        {
            var affix = candidates[Random.Shared.Next(candidates.Length)];
            var config = GameTableCatalog.Instance.GetTable<RelicSubAffixConfigExcel>().GetData(row.SubAffixGroup * 100 + affix.Id);
            affix.Count++; affix.Step += (uint)Random.Shared.Next(checked((int)config.StepNum + 1));
        }
        player.Inventory.Spend(cost); relic.ReforgeAffixes = preview; relic.BlockedAffix = blocked; player.MarkDirty();
    }
    public void ConfirmReforge(uint id, bool useOld)
    {
        player.RequireLock(); var relic = Get(id);
        if (relic.ReforgeAffixes.Length == 0) throw new PlayerActionException(1, "遗器没有待确认的重掷结果。");
        if (!useOld) relic.SubAffixes = relic.ReforgeAffixes;
        relic.ReforgeAffixes = []; relic.BlockedAffix = 0; player.MarkDirty();
    }
    public IEnumerable<Relic> ToProto() => player.SaveData.Inventory.Relics.Values.OrderBy(item => item.UniqueId).Select(item =>
    {
        Relic result = new() { UniqueId = item.UniqueId, Tid = item.ItemId, Level = item.Level, MainAffixId = item.MainAffixId,
            EquipAvatarId = item.AvatarId, IsProtected = item.Protected, Exp = item.Exp, IsDiscarded = item.Discarded, RelicSubstatBlocked = item.BlockedAffix };
        result.SubAffixList.Add(item.SubAffixes.Select(affix => new RelicAffix { AffixId = affix.Id, Cnt = affix.Count, Step = affix.Step }));
        result.SubAffixTempList.Add(item.ReforgeAffixes.Select(affix => new RelicAffix { AffixId = affix.Id, Cnt = affix.Count, Step = affix.Step }));
        return result;
    });
}
