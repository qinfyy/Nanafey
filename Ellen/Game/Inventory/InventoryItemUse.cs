using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game.Inventory;

public sealed class InventoryItemUse(Player player)
{
    public ItemList Use(uint itemId, uint count, uint optionalReward, uint avatarId)
    {
        player.RequireLock();
        var item = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(itemId);
        if (item.UseMethod is ItemUseMethod.FixedRewardGift or ItemUseMethod.PlayerSelectedReward)
        {
            if (item.CustomDataList.Length != 1 || count is 0 or > 1000) throw new PlayerActionException(1, "物品使用参数无效。");
            var use = GameTableCatalog.Instance.GetTable<ItemUseDataExcel>().GetData(item.CustomDataList[0]);
            if (use.UseMultipleMax > 0 && count > use.UseMultipleMax) throw new PlayerActionException(1, "物品使用数量超过上限。");
            uint[] rewards = item.UseMethod == ItemUseMethod.FixedRewardGift && optionalReward == 0 ? use.UseParam :
                item.UseMethod == ItemUseMethod.PlayerSelectedReward && use.UseParam.Contains(optionalReward) ? [optionalReward] : [];
            if (rewards.Length == 0) throw new PlayerActionException(1, "礼包奖励选择无效。");
            Dictionary<uint, uint> grants = [];
            foreach (uint rewardId in rewards)
            {
                var reward = GameTableCatalog.Instance.GetTable<RewardDataExcel>().GetData(rewardId);
                if (reward.IsSpecial) throw new PlayerActionException(1, "特殊礼包尚未接入。");
                void Add(uint id, uint amount) { if (id != 0 && amount != 0) grants[id] = checked(grants.GetValueOrDefault(id) + amount * count); }
                Add(1, reward.Hcoin); Add(reward.ItemID_1, reward.Count_1); Add(reward.ItemID_2, reward.Count_2);
                Add(reward.ItemID_3, reward.Count_3); Add(reward.ItemID_4, reward.Count_4); Add(reward.ItemID_5, reward.Count_5); Add(reward.ItemID_6, reward.Count_6);
            }
            player.Inventory.Check(new Dictionary<uint, uint> { [itemId] = count }); player.Inventory.Exchange.ValidateRewards(grants);
            player.Inventory.Spend(new Dictionary<uint, uint> { [itemId] = count });
            return player.Inventory.Exchange.GrantRewards(grants);
        }
        if (item.ItemSubType != ItemSubType.Food || item.CustomDataList.Length != 1 || count is 0 or > 1000)
            throw new PlayerActionException(1, "该物品使用方式尚未接入。");
        var food = GameTableCatalog.Instance.GetTable<ItemUseBuffDataExcel>().GetData(item.CustomDataList[0]);
        if (food.UseMultipleMax > 0 && count > food.UseMultipleMax) throw new PlayerActionException(1, "食物使用数量超过上限。");
        var targets = avatarId == 0 ? player.Lineups.Current.Slots.Values.Select(player.Characters.Get).ToArray() : [player.Characters.Get(avatarId)];
        if (targets.Length == 0) throw new PlayerActionException(1, "当前队伍没有角色。");
        player.Inventory.Check(new Dictionary<uint, uint> { [itemId] = count });
        foreach (var avatar in targets)
        {
            avatar.Hp = Math.Min(10000, checked(avatar.Hp + (uint)Math.Max(0, food.PreviewHPRecoveryValue * count + food.PreviewHPRecoveryPercent * 10000 * count)));
            avatar.Sp = Math.Min(10000, checked(avatar.Sp + (uint)Math.Max(0, food.PreviewPowerPercent * 10000 * count)));
            player.SaveData.Inventory.FoodBuffs[avatar.AvatarId] = checked(player.SaveData.Inventory.FoodBuffs.GetValueOrDefault(avatar.AvatarId) + count);
        }
        if (food.PreviewSkillPoint > 0) player.Lineups.Current.Mp = Math.Min(5, checked(player.Lineups.Current.Mp + (uint)Math.Ceiling(food.PreviewSkillPoint * count)));
        player.Inventory.Spend(new Dictionary<uint, uint> { [itemId] = count }); player.MarkDirty(); player.Lineups.SendCurrent();
        ItemList result = new(); result.ItemList_.Add(new Item { ItemId = itemId, Num = count }); return result;
    }
}
