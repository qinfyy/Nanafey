using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Rows;
using Ellen.Resources.Tables;

namespace Ellen.Game.Inventory;

public sealed class InventoryUnlocks(Player player)
{
    public bool IsUnlock(ItemRow row) => row.ItemSubType is ItemSubType.HeadIcon or ItemSubType.ChatBubble or ItemSubType.PhoneTheme
        or ItemSubType.PhoneCase or ItemSubType.PersonalCard or ItemSubType.AvatarSkin;
    public IEnumerable<uint> Owned(ItemSubType type) => player.SaveData.Inventory.Items.Where(item => item.Value > 0 &&
        GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetRowById(item.Key)?.ItemSubType == type).Select(item => item.Key).Order();
    public BoardDataSync Board()
    {
        BoardDataSync result = new() { Signature = player.SaveData.Profile.Signature };
        result.UnlockedHeadIconList.Add(Owned(ItemSubType.HeadIcon).Append(player.SaveData.Profile.HeadIcon).Distinct().Select(id => new HeadIcon { Id = id }));
        return result;
    }
    public void Notify(uint id)
    {
        player.RequireLock();
        var row = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(id);
        switch (row.ItemSubType)
        {
            case ItemSubType.ChatBubble: player.Send(CmdIds.UnlockChatBubbleScNotify, new UnlockChatBubbleScNotify { BubbleId = id }); break;
            case ItemSubType.PhoneTheme: player.Send(CmdIds.UnlockPhoneThemeScNotify, new UnlockPhoneThemeScNotify { ThemeId = id }); break;
            case ItemSubType.PhoneCase: player.Send(CmdIds.UnlockPhoneCaseScNotify, new UnlockPhoneCaseScNotify { PhoneCaseId = id }); break;
            case ItemSubType.AvatarSkin: player.Send(CmdIds.UnlockAvatarSkinScNotify, new UnlockAvatarSkinScNotify { SkinId = id }); break;
        }
    }
    public void Select(ItemSubType type, uint id)
    {
        player.RequireLock();
        bool initial = type == ItemSubType.HeadIcon && id == player.SaveData.Profile.HeadIcon || type != ItemSubType.HeadIcon && id == 0;
        if (!initial && !Owned(type).Contains(id)) throw new PlayerActionException(1, "尚未解锁该外观。");
        var profile = player.SaveData.Profile;
        switch (type)
        {
            case ItemSubType.HeadIcon: profile.HeadIcon = id; break;
            case ItemSubType.ChatBubble: profile.ChatBubble = id; break;
            case ItemSubType.PhoneTheme: profile.PhoneTheme = id; break;
            case ItemSubType.PhoneCase: profile.PhoneCase = id; break;
            case ItemSubType.PersonalCard: profile.PersonalCard = id; break;
            default: throw new PlayerActionException(1, "外观类型无效。");
        }
        player.MarkDirty();
    }
    public GetPhoneDataScRsp Phone()
    {
        var profile = player.SaveData.Profile;
        GetPhoneDataScRsp result = new() { CurChatBubble = profile.ChatBubble, CurPhoneTheme = profile.PhoneTheme, CurPhoneCaseId = profile.PhoneCase };
        result.OwnedChatBubbles.Add(Owned(ItemSubType.ChatBubble).Append(0u).Distinct());
        result.OwnedPhoneThemes.Add(Owned(ItemSubType.PhoneTheme).Append(0u).Distinct());
        result.OwnedPhoneCases.Add(Owned(ItemSubType.PhoneCase).Append(0u).Distinct());
        return result;
    }
    public void Grant(uint id)
    {
        player.RequireLock(); var row = GameTableCatalog.Instance.GetTable<ItemConfigExcel>().GetData(id);
        if (!IsUnlock(row)) throw new PlayerActionException(1, "该物品不是可解锁外观。");
        bool fresh = !Owned(row.ItemSubType).Contains(id);
        player.SaveData.Inventory.Items[id] = 1; player.MarkDirty();
        if (fresh) Notify(id);
    }
}
