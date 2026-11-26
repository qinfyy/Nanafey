using Ellen.Database;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Tables;

namespace Ellen.Game;

public sealed partial class CharacterLogic
{
    public uint BaseId(uint id)
    {
        uint baseId = GameTableCatalog.Instance.GetTable<MultiplePathAvatarConfigExcel>().GetRowById(id)?.BaseAvatarID ?? 0;
        return baseId == 0 ? id : baseId;
    }
    public uint ActivePath(uint id) => Player.SaveData.CurrentAvatarPaths.GetValueOrDefault(BaseId(id), id);
    public IEnumerable<AvatarData> BaseAvatars => Data.Values.Where(avatar => BaseId(avatar.AvatarId) == avatar.AvatarId).OrderBy(avatar => avatar.AvatarId);
    public IEnumerable<uint> UnlockedPaths => Data.Keys.Where(id => GameTableCatalog.Instance.GetTable<MultiplePathAvatarConfigExcel>().GetRowById(id) is not null).Order();
    public AvatarData Progression(uint id) => Get(BaseId(id));
    public AvatarData Equippable(uint id) => Get(id == BaseId(id) ? ActivePath(id) : id);
    public override void OnLoad()
    {
        Player.RequireLock();
        // 与 LC 一样，为已有基础角色准备所有命途；培养共用，装备、星魂和行迹各自保留。
        foreach (var row in GameTableCatalog.Instance.GetTable<MultiplePathAvatarConfigExcel>().Rows)
            if (Data.ContainsKey(row.BaseAvatarID) && !Data.ContainsKey(row.AvatarID) &&
                GameTableCatalog.Instance.GetTable<AvatarConfigExcel>().GetRowById(row.AvatarID) is not null) Add(row.AvatarID, false);
        foreach (uint id in UnlockedPaths)
        {
            uint baseId = BaseId(id); uint current = Player.SaveData.CurrentAvatarPaths.GetValueOrDefault(baseId);
            if (current != 0 && (BaseId(current) != baseId || !Data.ContainsKey(current))) Player.SaveData.CurrentAvatarPaths.Remove(baseId);
        }
        foreach (var group in UnlockedPaths.GroupBy(BaseId))
            if (!Player.SaveData.CurrentAvatarPaths.ContainsKey(group.Key))
            {
                uint defaultPath = group.FirstOrDefault(id => id == group.Key);
                Player.SaveData.CurrentAvatarPaths[group.Key] = defaultPath == 0 ? group.Min() : defaultPath;
                Player.MarkDirty(false);
            }
        CopyProgression();
        Player.Inventory.ReconcileEquipmentLinks();
    }
    public override void BeforeSave() => CopyProgression();
    private void CopyProgression()
    {
        foreach (var avatar in Data.Values)
        {
            uint baseId = BaseId(avatar.AvatarId);
            if (baseId == avatar.AvatarId || !Data.TryGetValue(baseId, out var source)) continue;
            avatar.Level = source.Level; avatar.Exp = source.Exp; avatar.Promotion = source.Promotion;
            avatar.FirstMet = source.FirstMet; avatar.TakenPromotionRewards = source.TakenPromotionRewards; avatar.Marked = source.Marked;
        }
    }
    public uint ValidatePath(uint id)
    {
        Player.RequireLock(); var row = GameTableCatalog.Instance.GetTable<MultiplePathAvatarConfigExcel>().GetRowById(id)
            ?? throw new PlayerActionException(1, "角色命途不存在。");
        Get(id); Get(row.BaseAvatarID);
        if ((uint)row.Gender != 0 && Player.SaveData.Profile.Gender != 0 && (uint)row.Gender != Player.SaveData.Profile.Gender)
            throw new PlayerActionException(1, "角色命途与开拓者性别不匹配。");
        return row.BaseAvatarID;
    }
    public void SetPaths(IEnumerable<uint> ids)
    {
        var changes = ids.Select(id => (Id: id, BaseId: ValidatePath(id))).ToArray();
        if (changes.Length is 0 or > 8 || changes.Select(item => item.BaseId).Distinct().Count() != changes.Length)
            throw new PlayerActionException(1, "命途切换列表无效。");
        foreach (var change in changes)
        {
            foreach (uint slot in Player.Lineups.Current.Slots.Where(item => BaseId(item.Value) == change.BaseId).Select(item => item.Key).ToArray())
                Player.Lineups.Current.Slots[slot] = change.BaseId;
            Player.SaveData.CurrentAvatarPaths[change.BaseId] = change.Id;
        }
        Player.MarkDirty(); Player.Save(); Player.Sync();
        foreach (var change in changes)
            Player.Send(CmdIds.AvatarPathChangedNotify, new AvatarPathChangedNotify
                { BaseAvatarId = change.BaseId, CurMultiPathAvatarType = (MultiPathAvatarType)change.Id });
        Player.Lineups.SendCurrent();
    }
    public void UnlockPath(uint id)
    {
        Player.RequireLock(); var row = GameTableCatalog.Instance.GetTable<MultiplePathAvatarConfigExcel>().GetRowById(id)
            ?? throw new PlayerActionException(1, "角色命途不存在。");
        Get(row.BaseAvatarID); if (!Data.ContainsKey(id)) Add(id);
    }
}
