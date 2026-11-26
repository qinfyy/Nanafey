using Ellen.Configuration;
using Ellen.Database;
using Ellen.Game.Inventory;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Tables;

namespace Ellen.Game;

public sealed partial class CharacterLogic(Player player) : PlayerLogicBase(player)
{
    private Dictionary<uint, AvatarData> Data => Player.SaveData.Avatars;
    public override void OnCreate() { foreach (uint id in Config.GameData.InitialAvatarIds) Add(id); }
    public AvatarData Get(uint id) => Data.GetValueOrDefault(id) ?? throw new PlayerActionException(1, "角色不存在。");
    public uint ValidateProperties(uint id, uint? level = null, uint? rank = null, uint? promotion = null, uint? skill = null)
    {
        Player.RequireLock();
        var row = GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetData(id);
        uint targetLevel = level ?? Data.GetValueOrDefault(BaseId(id))?.Level ?? 1;
        var stages = GameTableCatalog.Instance.GetTable<AvatarPromotionConfigExcel>().Rows.Where(item => item.AvatarID == id).OrderBy(item => item.Promotion).ToArray();
        var stage = promotion is { } p ? stages.FirstOrDefault(item => item.Promotion == p)
            : level.HasValue ? stages.FirstOrDefault(item => item.MaxLevel >= targetLevel)
            : stages.FirstOrDefault(item => item.Promotion == (Data.GetValueOrDefault(BaseId(id))?.Promotion ?? 0));
        if (targetLevel == 0 || stage is null || targetLevel > stage.MaxLevel || (rank ?? 0) > row.MaxRank || skill is 0 or > 15)
            throw new PlayerActionException(1, $"角色 {id} 的等级、突破、星魂或行迹参数无效。");
        return stage.Promotion;
    }
    public void Grant(uint id, uint? level = null, uint? rank = null, uint? promotion = null, uint? skill = null)
    {
        uint stage = ValidateProperties(id, level, rank, promotion, skill);
        if (!Data.ContainsKey(id)) Add(id);
        var avatar = Get(id); var progression = Progression(id);
        if (level.HasValue) { progression.Level = level.Value; progression.Exp = 0; }
        progression.Promotion = stage; CopyProgression();
        if (rank.HasValue) avatar.Rank = rank.Value;
        if (skill.HasValue)
            foreach (var point in GameTableCatalog.Instance.GetTable<AvatarSkillTreeConfigExcel>().Rows.Where(item => item.AvatarID == id && item.EnhancedID == 0).GroupBy(item => item.PointID))
            {
                var available = point.Where(item => item.Level <= skill.Value && item.AvatarLevelLimit <= avatar.Level && item.AvatarPromotionLimit <= stage)
                    .OrderByDescending(item => item.Level).FirstOrDefault();
                if (available is not null) avatar.Skills[point.Key] = available.Level;
            }
        Player.MarkDirty();
    }
    public void RefillEnergy(uint id) { Player.RequireLock(); Equippable(id).Sp = 10000; Player.MarkDirty(); }
    public void Add(uint id)
        => Add(id, true);
    private void Add(uint id, bool trigger)
    {
        Player.RequireLock(); GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetData(id);
        if (Data.ContainsKey(id)) throw new PlayerActionException(1, "重复角色转换尚未接入。");
        uint baseId = BaseId(id);
        if (baseId != id && !Data.ContainsKey(baseId)) Add(baseId, trigger);
        AvatarData avatar = new() { AvatarId = id, FirstMet = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
        foreach (var skill in GameTableCatalog.Instance.GetTable<AvatarSkillTreeConfigExcel>().Rows.Where(row => row.AvatarID == id && row.EnhancedID == 0 && row.DefaultUnlock && row.Level == 1))
            avatar.Skills[skill.PointID] = skill.Level;
        Data.Add(id, avatar); CopyProgression();
        if (GameTableCatalog.Instance.GetTable<MultiplePathAvatarConfigExcel>().GetRowById(id) is not null)
            Player.SaveData.CurrentAvatarPaths.TryAdd(baseId, id);
        Player.MarkDirty(); if (trigger) Player.Trigger(PlayerEventType.AvatarObtained, checked((int)id));
    }
    public IEnumerable<PileItem> ExpUp(uint id, ItemCostList costs)
    {
        var avatar = Progression(id); uint baseId = BaseId(id); var row = GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetData(baseId);
        var promotion = GameTableCatalog.Instance.GetTable<AvatarPromotionConfigExcel>().GetData(checked(baseId * 10 + avatar.Promotion));
        if (avatar.Level >= promotion.MaxLevel || costs is null) throw new PlayerActionException(1, "角色已达到当前等级上限。");
        var materials = InventoryLogic.Costs(costs.ItemList); if (materials.Count == 0) throw new PlayerActionException(1, "未选择经验材料。");
        ulong added = 0;
        foreach (var (item, count) in materials)
        {
            var expItem = GameTableCatalog.Instance.GetTable<AvatarExpItemConfigExcel>().GetData(item);
            added = checked(added + (ulong)expItem.Exp * count);
        }
        uint level = avatar.Level; ulong exp = avatar.Exp + added;
        while (level < promotion.MaxLevel)
        {
            uint required = GameTableCatalog.Instance.GetTable<ExpTypeExcel>().GetData(checked(row.ExpGroup * 100 + level)).Exp;
            if (required == 0) throw new InvalidDataException("角色升级经验配置为零。");
            if (exp < required) break;
            exp -= required; level++;
        }
        uint money = checked((uint)(added / 10)); materials[2] = checked(materials.GetValueOrDefault(2u) + money);
        Player.Inventory.Spend(materials); avatar.Level = level; avatar.Exp = level == promotion.MaxLevel ? 0 : checked((uint)exp); Player.MarkDirty();
        List<PileItem> returned = [];
        if (level == promotion.MaxLevel)
            foreach (var item in GameTableCatalog.Instance.GetTable<AvatarExpItemConfigExcel>().Rows.Where(item => item.Exp > 0).OrderByDescending(item => item.Exp))
            {
                uint count = checked((uint)(exp / item.Exp)); if (count == 0) continue;
                Player.Inventory.Grant(item.ItemID, count); exp -= (ulong)count * item.Exp;
                returned.Add(new PileItem { ItemId = item.ItemID, ItemNum = count });
            }
        Player.Trigger(PlayerEventType.AvatarLevelChanged, checked((int)id), checked((int)level));
        return returned;
    }
    public void Promote(uint id, IEnumerable<ItemCost> provided)
    {
        var avatar = Progression(id); uint baseId = BaseId(id); var config = GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetData(baseId);
        if (avatar.Promotion >= config.MaxPromotion) throw new PlayerActionException(1, "角色已达到最大突破等级。");
        var current = GameTableCatalog.Instance.GetTable<AvatarPromotionConfigExcel>().GetData(baseId * 10 + avatar.Promotion);
        _ = GameTableCatalog.Instance.GetTable<AvatarPromotionConfigExcel>().GetData(baseId * 10 + avatar.Promotion + 1);
        if (avatar.Level < current.MaxLevel || Player.SaveData.Profile.Level < current.PlayerLevelRequire || Player.SaveData.Profile.WorldLevel < current.WorldLevelRequire)
            throw new PlayerActionException(1, "尚未达到突破条件。");
        var expected = InventoryLogic.Costs(current.PromotionCostList); InventoryLogic.MatchCosts(InventoryLogic.Costs(provided), expected);
        Player.Inventory.Spend(expected); avatar.Promotion++; Player.MarkDirty();
    }
    public void RankUp(uint id, uint rank, ItemCostList provided)
    {
        var avatar = Equippable(id); id = avatar.AvatarId; var config = GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetData(id);
        if (rank != avatar.Rank + 1 || rank > config.MaxRank || provided is null) throw new PlayerActionException(1, "星魂等级无效。");
        var expected = new Dictionary<uint, uint> { [checked(id + 10000)] = 1 };
        InventoryLogic.MatchCosts(InventoryLogic.Costs(provided.ItemList), expected); Player.Inventory.Spend(expected); avatar.Rank = rank; Player.MarkDirty();
    }
    public void UnlockSkill(uint point, uint level, IEnumerable<ItemCost> provided)
    {
        var row = GameTableCatalog.Instance.GetTable<AvatarSkillTreeConfigExcel>().GetData(checked(point * 100 + level));
        var avatar = Get(row.AvatarID); var progression = Progression(row.AvatarID);
        if (row.EnhancedID != 0 || level != avatar.Skills.GetValueOrDefault(point) + 1 || level > row.MaxLevel || progression.Level < row.AvatarLevelLimit || progression.Promotion < row.AvatarPromotionLimit ||
            row.PrePoint.Any(id => avatar.Skills.GetValueOrDefault(id) == 0)) throw new PlayerActionException(1, "未达到行迹解锁条件。");
        var expected = InventoryLogic.Costs(row.MaterialList); InventoryLogic.MatchCosts(InventoryLogic.Costs(provided), expected);
        Player.Inventory.Spend(expected); avatar.Skills[point] = level; Player.MarkDirty();
    }
    public void SetEnhancedId(uint id, uint enhancedId)
    {
        Player.RequireLock();
        var avatar = Equippable(id);
        if (enhancedId != 0 && !GameTableCatalog.Instance.GetTable<AvatarSkillTreeConfigExcel>().Rows
            .Any(row => row.AvatarID == avatar.AvatarId && row.EnhancedID == enhancedId))
            throw new PlayerActionException(1, "角色没有对应的强化技能。");
        if (avatar.EnhancedId == enhancedId) return;
        avatar.EnhancedId = enhancedId;
        Player.MarkDirty();
    }
    public void Dress(uint id, uint equipmentId)
    {
        Player.RequireLock(); var avatar = Equippable(id); id = avatar.AvatarId; var equipment = Player.Inventory.GetEquipment(equipmentId);
        if (GameTableCatalog.Instance.GetTable<EquipmentConfigExcel>().GetData(equipment.ItemId).AvatarBaseType !=
            GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetData(id).AvatarBaseType)
            throw new PlayerActionException(1, "光锥与角色命途不匹配。");
        if (avatar.EquipmentId == equipmentId) return;
        uint previousId = equipment.AvatarId, replacedId = avatar.EquipmentId;
        if (equipment.AvatarId != 0)
        {
            var previous = Get(equipment.AvatarId); previous.EquipmentId = replacedId;
        }
        if (replacedId != 0) Player.Inventory.SetEquipped(replacedId, previousId);
        Player.Inventory.SetEquipped(equipmentId, id); avatar.EquipmentId = equipmentId; Player.MarkDirty();
    }
    public void TakeOff(uint id)
    {
        Player.RequireLock(); var avatar = Equippable(id); if (avatar.EquipmentId == 0) return;
        Player.Inventory.SetEquipped(avatar.EquipmentId, 0); avatar.EquipmentId = 0; Player.MarkDirty();
    }
    public void SetTrailblazerGender(uint gender)
    {
        Player.RequireLock(); uint id = gender == 1 ? 8001u : 8002u;
        if (!Data.ContainsKey(id)) Add(id);
        uint baseId = BaseId(id), current = ActivePath(baseId);
        uint selected = gender == 1 ? current % 2 == 0 ? current - 1 : current : current % 2 == 1 ? current + 1 : current;
        if (!Data.ContainsKey(selected)) Add(selected);
        Player.SaveData.CurrentAvatarPaths[baseId] = selected; Player.MarkDirty();
    }
    public ItemList TakePromotionReward(uint id, uint promotion)
    {
        var avatar = Progression(id);
        if (promotion == 0 || promotion % 2 == 0 || promotion > avatar.Promotion || avatar.TakenPromotionRewards.Contains(promotion))
            throw new PlayerActionException(1, "突破奖励不可领取。");
        // 沿用两份参考服的常驻跃迁券奖励规则。
        Player.Inventory.Grant(101, 1); avatar.TakenPromotionRewards = [.. avatar.TakenPromotionRewards, promotion]; Player.MarkDirty();
        ItemList result = new(); result.ItemList_.Add(new Item { ItemId = 101, Num = 1 }); return result;
    }
    public AvatarBasicInfo Basic(AvatarData avatar)
    {
        avatar = Progression(avatar.AvatarId);
        AvatarBasicInfo result = new() { BaseAvatarId = avatar.AvatarId, Level = avatar.Level, Exp = avatar.Exp, Promotion = avatar.Promotion,
            FirstMetTimestamp = checked((ulong)avatar.FirstMet), IsMarked = avatar.Marked, CurMultiPathAvatarType = ActivePath(avatar.AvatarId) };
        result.HasTakenPromotionRewardList.Add(avatar.TakenPromotionRewards); return result;
    }
    public AvatarDetailInfo Detail(AvatarData avatar)
    {
        AvatarDetailInfo result = new() { AvatarId = avatar.AvatarId, Rank = avatar.Rank, EquipmentInternalId = avatar.EquipmentId,
            AvatarDressedSkinId = avatar.SkinId, ChosenEnhancedSkillId = avatar.EnhancedId };
        result.EquipRelicList.Add(Player.Inventory.Relics.Equipped(avatar.AvatarId));
        foreach (var (point, level) in avatar.Skills.OrderBy(item => item.Key))
        {
            var row = GameTableCatalog.Instance.GetTable<AvatarSkillTreeConfigExcel>().GetData(point * 100 + level);
            if (row.EnhancedID != avatar.EnhancedId) continue;
            result.AvatarSpecialSkillTree.Add(new AvatarSpecialSkillTree { AnchorLevel = (uint)row.AnchorType, Level = level });
        }
        return result;
    }
    public AvatarSync ToSync()
    {
        AvatarSync result = new();
        result.AvatarList.Add(BaseAvatars.Select(Basic));
        result.AvatarDetailInfo.Add(Data.Values.OrderBy(item => item.AvatarId).Select(Detail));
        return result;
    }
}
